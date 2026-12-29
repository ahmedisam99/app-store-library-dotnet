using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace AppleSpec;

// A documented path the client does not implement never fails, since the client covers only part of
// Apple's API so far and Apple adds more every release.
public static class ConnectCheck
{
    private const string Framework = "appstoreconnectapi";
    private const string ClientProject = "Enjna.AppStoreConnectApi";
    private const string DocumentationBase = "https://developer.apple.com/documentation/appstoreconnectapi/";

    private const string UpdateFlag = "--update-baseline";

    // Exempt: three upload helpers that PUT to absolute URLs Apple hands back, three pagination
    // walkers that follow an opaque cursor, one constructor shorthand, and Dispose.
    private static readonly string[] NonEndpointMethods =
    [
        "UploadAssetAsync",
        "UploadFileAsync",
        "ComputeSourceFileChecksum",
        "GetNextPageAsync",
        "EnumeratePagesAsync",
        "EnumerateResourcesAsync",
        "ForIndividualKey",
        "Dispose"
    ];

    // Apple's type name → the class that models it, where the package chose another name.
    private static readonly Dictionary<string, string> RenamedTypes = new(StringComparer.Ordinal)
    {
        // The package models the reply a developer writes, Apple's CustomerReviewResponseV1, under the
        // plainer name. Apple's own CustomerReviewResponse is a response envelope the package doesn't model.
        ["CustomerReviewResponseV1"] = "CustomerReviewResponse",
        ["BetaTester.Attributes.AppDevices"] = "BetaTesterAppDevice",
        ["ErrorResponse.Errors"] = "ErrorDetail",
        ["GameCenterMatchmakingRuleSetTest.Attributes.MatchmakingResults"] = "GameCenterMatchmakingResult",
        ["HttpHeader"] = "UploadOperationHeader",
        ["Location"] = "GameCenterMatchmakingLocation",
        ["PagingInformation"] = "PagingMeta",
        ["PagingInformation.Paging"] = "PagingInformation",
        ["Property"] = "GameCenterMatchmakingProperty"
    };

    // Request members that Apple deprecates, still requires, and names no replacement for. Every caller
    // has to set them, so an [Obsolete] would be a warning nobody could avoid.
    private static readonly string[] RequiredThoughDeprecated =
    [
        "AppEncryptionDeclarationCreateRequest.Data.Relationships.app"
    ];

    // Apple gives a library asset an attributes type for each state, and a placement one for each media
    // type. The package has one class for all of them, so each is compared with that class.
    private static readonly Regex AttributesVariant = new(@"^(AppAssetLibrary(?:Image|Video|Placement))\w+Attributes$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    // OpenAPI puts a shared parameters array beside the verbs under a path.
    private static readonly string[] HttpVerbs =
    [
        "get", "put", "post", "delete", "options", "head", "patch", "trace"
    ];

    private static readonly Regex PathParameter = new(@"\{[^}]*\}", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    // Apple states some deprecations only in the description of the member or the value, and leaves its flag off.
    private static readonly Regex ProseDeprecation = new(@"^\**This (attribute|property|permission) is deprecated\b", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex VersionedPath = new(@"^/v([0-9]+)(/.*)$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static CheckReport Run(SpecPaths paths)
    {
        var report = new CheckReport { Title = "App Store Connect" };
        var specFile = Path.Combine(paths.FrameworkDir(Framework), "openapi.json");

        if (!File.Exists(specFile))
        {
            report.Failures.Add(new CheckItem("Snapshot", $"spec/{Framework}/openapi.json", "not in the working tree; run `sync` before `check`."));
            return report;
        }

        using var document = JsonDocument.Parse(File.ReadAllBytes(specFile));

        if (!document.RootElement.TryGetProperty("paths", out var specPaths) || specPaths.ValueKind != JsonValueKind.Object)
        {
            report.Failures.Add(new CheckItem("Snapshot", $"spec/{Framework}/openapi.json", "carries no `paths` object; the snapshot is not an OpenAPI document."));
            return report;
        }

        var clientDir = Path.Combine(paths.SourceDir, ClientProject);

        if (!Directory.Exists(clientDir))
        {
            report.Failures.Add(new CheckItem("Snapshot", $"src/{ClientProject}", "not in the working tree; there is nothing to check."));
            return report;
        }

        var spec = ReadSpec(document.RootElement, specPaths);
        var pages = ReadPages(paths.FrameworkDir(Framework), report);
        MergeDeprecations(spec, pages);
        MergeMemberDeprecations(document.RootElement, pages);
        var surface = ConnectInventory.Read(clientDir);

        if (surface.Calls.Count == 0)
        {
            // Zero is never right, and reading it as "nothing implemented" would report all 966
            // documented paths as gaps. The walker has lost the client, not the client its endpoints.
            report.Failures.Add(new CheckItem("Call site the walker could not read", $"src/{ClientProject}", "no requests recovered at all; the walker no longer recognizes the client."));
            return report;
        }

        var updating = Environment.GetCommandLineArgs().Contains(UpdateFlag);
        var implemented = Resolve(surface, spec, report);
        var baseline = LoadBaseline(paths, report, updating);

        Summarize(report, spec, implemented, baseline);
        ReportGaps(report, spec, implemented, surface, baseline);
        CheckDeprecatedOperations(report, spec, implemented);

        var models = ConnectInventory.ReadModels(clientDir);
        CheckDeprecatedModels(report, pages, models);
        CheckModelMembers(report, pages, models);
        CheckModelLinks(report, pages, models);

        if (updating)
        {
            WriteBaseline(paths, report, spec, implemented);
        }

        return report;
    }

    private static Dictionary<Route, ConnectCall> Resolve(ConnectSurface surface, SpecSnapshot spec, CheckReport report)
    {
        var implemented = new Dictionary<Route, ConnectCall>();
        var undocumented = new List<CheckItem>();
        var links = new List<CheckItem>();
        var duplicates = new List<CheckItem>();

        foreach (var call in surface.Calls.OrderBy(call => call.Method, StringComparer.Ordinal))
        {
            var route = new Route(call.Verb, Normalize(call.Path));
            var expected = SeeAlsoFor(route);

            // Checked before anything else can skip this call site: the link is a second, separately
            // hand-written encoding of the route, and a disagreement is a real bug in one of the two.
            if (call.SeeAlso is null)
            {
                links.Add(new CheckItem("Documentation link", call.Method, $"no `<seealso>` route link; expected {expected}."));
            }
            else if (!string.Equals(call.SeeAlso, expected, StringComparison.Ordinal))
            {
                links.Add(new CheckItem("Documentation link", call.Method, $"points at {call.SeeAlso} but issues {route}, which is {expected}."));
            }

            if (implemented.TryGetValue(route, out var first))
            {
                // The whole mapping rests on one method per route; two of them means the counts
                // below describe something other than the client's surface.
                duplicates.Add(new CheckItem("Two methods, one route", route.ToString(), $"`{first.Method}` and `{call.Method}` both issue it."));
                continue;
            }

            implemented.Add(route, call);

            if (!spec.Operations.ContainsKey(route))
            {
                undocumented.Add(new CheckItem("Route Apple no longer documents", route.ToString(), $"`{call.Method}` in {call.File} calls it; the specification does not list it."));
            }
        }

        foreach (var group in surface.Calls.GroupBy(call => call.Method, StringComparer.Ordinal).Where(group => group.Count() > 1))
        {
            duplicates.Add(new CheckItem("Method issuing more than one request", group.Key, $"issues {group.Count()} requests: {string.Join(", ", group.Select(call => $"{call.Verb} {call.Path}"))}."));
        }

        report.Failures.AddRange(undocumented);

        foreach (var problem in surface.Unreduced)
        {
            report.Failures.Add(new CheckItem("Call site the walker could not read", problem, "every request must be recoverable or the counts below are a lie."));
        }

        report.Failures.AddRange(links);
        report.Failures.AddRange(duplicates);

        return implemented;
    }

    private static void Summarize(CheckReport report, SpecSnapshot spec, Dictionary<Route, ConnectCall> implemented, ConnectBaseline? baseline)
    {
        var implementedPaths = implemented.Keys.Select(route => route.Path).Distinct(StringComparer.Ordinal).Count();

        report.Notes.Add($"{implemented.Count} operations across {implementedPaths} paths implemented; specification {spec.Version} documents {spec.Operations.Count} operations across {spec.Paths.Count} paths.");

        if (baseline is null)
        {
            report.Notes.Add("no baseline was read, so nothing below is marked new in this release.");
            return;
        }

        if (!string.Equals(baseline.SpecVersion, spec.Version, StringComparison.Ordinal))
        {
            report.Notes.Add($"specification version moved: {baseline.SpecVersion} → {spec.Version}.");
        }

        var recorded = baseline.Implemented.Select(entry => $"{entry.Verb} {entry.Path} {entry.Method}").ToHashSet(StringComparer.Ordinal);
        var live = implemented.Select(pair => $"{pair.Key.Verb} {pair.Key.Path} {pair.Value.Method}").ToHashSet(StringComparer.Ordinal);

        if (!recorded.SetEquals(live))
        {
            report.Notes.Add($"implemented baseline is stale: {live.Except(recorded).Count()} added, {recorded.Except(live).Count()} removed. Rerun with `{UpdateFlag}` and commit the diff.");
        }
    }

    private static void ReportGaps(CheckReport report, SpecSnapshot spec, Dictionary<Route, ConnectCall> implemented, ConnectSurface surface, ConnectBaseline? baseline)
    {
        var known = baseline?.SpecOperations.ToHashSet(StringComparer.Ordinal);
        var implementedPaths = implemented.Keys.Select(route => route.Path).ToHashSet(StringComparer.Ordinal);

        string Since(Route route) => known is null || known.Contains(route.ToString()) ? "" : " New in this release.";

        foreach (var operation in spec.Operations
            .Where(operation => !operation.Value.Deprecated
                && implementedPaths.Contains(operation.Key.Path)
                && !implemented.ContainsKey(operation.Key))
            .OrderBy(operation => operation.Key.Path, StringComparer.Ordinal)
            .ThenBy(operation => operation.Key.Verb, StringComparer.Ordinal))
        {
            report.Reports.Add(new CheckItem("Missing verb on an implemented path", operation.Key.ToString(), $"`{operation.Value.OperationId}`.{Since(operation.Key)}"));
        }

        var unimplemented = spec.Paths.Where(path => !implementedPaths.Contains(path)).ToList();
        var live = unimplemented.Where(spec.IsLive).OrderBy(path => path, StringComparer.Ordinal).ToList();
        var accounted = new HashSet<string>(StringComparer.Ordinal);

        foreach (var path in live)
        {
            var sibling = LowerVersionSibling(path, implementedPaths);

            if (sibling is null)
            {
                continue;
            }

            accounted.Add(path);
            report.Reports.Add(new CheckItem("Newer version of an implemented path", path, $"newer form of implemented `{sibling}`.{SincePath(spec, known, path)}"));
        }

        foreach (var path in live.Where(path => !accounted.Contains(path)))
        {
            var parent = Parent(path);

            if (parent is null || !implementedPaths.Contains(parent))
            {
                continue;
            }

            accounted.Add(path);
            report.Reports.Add(new CheckItem("Unimplemented path under an implemented one", path, $"hangs off implemented `{parent}`.{SincePath(spec, known, path)}"));
        }

        // Paths whose every operation is deprecated are left out, or the number stays permanently
        // inflated by surface Apple has already retired.
        var rest = live.Where(path => !accounted.Contains(path)).ToList();
        var retired = unimplemented.Count - live.Count;

        foreach (var path in rest.Where(path => NewOperationsOn(spec, known, path).Any()))
        {
            report.Reports.Add(new CheckItem("New operation away from anything implemented", path,
                $"{string.Join(", ", NewOperationsOn(spec, known, path).Select(route => route.Verb))}. New in this release."));
        }

        report.Reports.Add(new CheckItem(
            "Everything else Apple documents",
            $"{rest.Count} paths",
            $"neither a newer form of nor adjacent to anything implemented; {retired} fully deprecated paths excluded. Only the new ones are listed."));

        // An overload that hands over to the one that issues the request covers no route of its own.
        var issuing = surface.Calls.Select(call => call.Method).ToHashSet(StringComparer.Ordinal);

        foreach (var method in surface.NonEndpointMethods
            .Where(method => Array.IndexOf(NonEndpointMethods, method) < 0 && !issuing.Contains(method))
            .OrderBy(method => method, StringComparer.Ordinal))
        {
            report.Reports.Add(new CheckItem("Public method issuing no documented request", method, "either it should call an endpoint, or it belongs on this check's exemption list."));
        }
    }

    // Keeping a deprecated operation is fine, since Apple ships the replacement before it retires the
    // original. Keeping it without [Obsolete] is not: callers would build on it with no warning.
    private static void CheckDeprecatedOperations(CheckReport report, SpecSnapshot spec, Dictionary<Route, ConnectCall> implemented)
    {
        var marked = 0;

        foreach (var (route, call) in implemented
            .OrderBy(pair => pair.Key.Path, StringComparer.Ordinal)
            .ThenBy(pair => pair.Key.Verb, StringComparer.Ordinal))
        {
            if (!spec.Operations.TryGetValue(route, out var operation))
            {
                continue;
            }

            if (operation.Deprecated && call.Obsolete)
            {
                marked++;
            }
            else if (operation.Deprecated)
            {
                report.Failures.Add(new CheckItem("Deprecated operation not marked [Obsolete]", route.ToString(),
                    $"`{call.Method}` calls it; Apple deprecated it{Since(operation.DeprecatedAt)}.{Replacement(operation.Summary)}"));
            }
            else if (call.Obsolete)
            {
                // Wrong in the other direction: callers are steered off something Apple still supports.
                report.Failures.Add(new CheckItem("[Obsolete] on a current operation", route.ToString(),
                    $"`{call.Method}` is marked [Obsolete], but Apple documents `{operation.OperationId}` as current."));
            }
        }

        if (marked > 0)
        {
            report.Notes.Add($"{marked} implemented operations are ones Apple deprecated, each marked [Obsolete].");
        }
    }

    // Apple deprecates a type on its own page and leaves the nested Data, Attributes and Relationships
    // pages beneath it unflagged, so a page counts as deprecated when it or any enclosing page is.
    private static void CheckDeprecatedModels(CheckReport report, Dictionary<string, SpecPage> pages, Dictionary<string, ConnectModel> models)
    {
        Deprecation? DeprecationOf(string title)
        {
            // One class stands for every variant, so it follows the resource and not a single state.
            var start = AttributesVariant.Match(title) is { Success: true } variant ? variant.Groups[1].Value : title;

            for (var name = start; ; name = name[..name.LastIndexOf('.')])
            {
                if (pages.TryGetValue(name, out var page) && page.Deprecated is not null)
                {
                    return page.Deprecated;
                }

                if (!name.Contains('.'))
                {
                    return null;
                }
            }
        }

        foreach (var (title, page) in pages.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (ClassNameFor(title) is not { } className || !models.TryGetValue(className, out var model))
            {
                continue;
            }

            var deprecation = DeprecationOf(title);

            if (deprecation is not null && !model.Obsolete)
            {
                report.Failures.Add(new CheckItem("Deprecated type not marked [Obsolete]", model.Name,
                    $"models `{title}`, which Apple deprecated{Since(deprecation.At)}.{Replacement(deprecation.Summary?.Text)}"));
            }
            else if (deprecation is null && model.Obsolete)
            {
                report.Failures.Add(new CheckItem("[Obsolete] on a current type", model.Name,
                    $"is marked [Obsolete], but Apple documents `{title}` as current."));
            }

            if (model.Obsolete)
            {
                continue;
            }

            foreach (var member in MembersOf(pages, page))
            {
                if (IsDeprecated(member) && !(member.Required && RequiredThoughDeprecated.Contains($"{title}.{member.Name}")) && FindProperty(models, model, member.Name) is { Obsolete: false })
                {
                    report.Failures.Add(new CheckItem("Deprecated property not marked [Obsolete]", $"{model.Name}.{member.Name}",
                        $"Apple marks `{title}.{member.Name}` deprecated."));
                }
            }
        }
    }

    // A modelled type that lacks a documented property loses it on decode with no error, and an enum
    // that lacks a value reads it as _Unmapped, so both fail, as they do for the server package.
    private static void CheckModelMembers(CheckReport report, Dictionary<string, SpecPage> pages, Dictionary<string, ConnectModel> models)
    {
        var properties = 0;
        var values = 0;

        foreach (var (title, page) in pages.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            if (ClassNameFor(title) is not { } className || !models.TryGetValue(className, out var model))
            {
                continue;
            }

            foreach (var member in MembersOf(pages, page))
            {
                properties++;

                if (FindProperty(models, model, member.Name) is not { } property)
                {
                    // Apple deprecated it before the package had it, so it stays out, unless Apple requires it.
                    if (!member.Required && (IsDeprecated(member) || HoldsOnlyDeprecated(pages, member)))
                    {
                        continue;
                    }

                    report.Failures.Add(new CheckItem("Missing property", $"{title}.{member.Name}",
                        $"documented, but absent from {model.Name} ({model.File})."));
                    continue;
                }

                if (!models.TryGetValue(property.Type, out var @enum) || !@enum.IsEnum)
                {
                    continue;
                }

                var documented = AllowedValues(pages, member);
                values += documented.Count;

                if (documented.Count == 0)
                {
                    report.Failures.Add(new CheckItem("Blind", $"{title}.{member.Name}",
                        $"{@enum.Name} models it, but no values were found for it in the snapshot."));
                }

                foreach (var value in documented.Where(value => !@enum.Values.Contains(value)))
                {
                    report.Failures.Add(new CheckItem("Unmapped enum value", $"{title}.{member.Name}.{value}",
                        $"documented, but {@enum.Name} has no member carrying it, so it decodes as _Unmapped and the value is lost."));
                }
            }
        }

        if (properties == 0 || values == 0)
        {
            report.Failures.Add(new CheckItem("Blind", $"src/{ClientProject}/Models",
                $"{properties} properties and {values} enum values were compared; neither can be zero."));
        }

        report.Notes.Add($"{properties} documented properties and {values} enum values were compared against the models.");
    }

    // A class that stands for several of Apple's types links to one of them.
    private static void CheckModelLinks(CheckReport report, Dictionary<string, SpecPage> pages, Dictionary<string, ConnectModel> models)
    {
        foreach (var types in pages
            .OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .GroupBy(pair => ClassNameFor(pair.Key), pair => $"https://developer.apple.com/documentation/{pair.Value.Slug}"))
        {
            if (types.Key is { } className
                && models.TryGetValue(className, out var model)
                && !types.Intersect(model.SeeAlso, StringComparer.OrdinalIgnoreCase).Any())
            {
                report.Failures.Add(new CheckItem("Documentation link", model.Name, $"no `<seealso>` to its own page; expected {types.First()}."));
            }
        }
    }

    // A page's own members and those of the types it inherits from. ReadPages fails when one is missing.
    private static IEnumerable<Member> MembersOf(Dictionary<string, SpecPage> pages, SpecPage page) =>
        (page.Properties ?? [])
            .Concat((page.InheritsFrom ?? [])
                .Where(pages.ContainsKey)
                .SelectMany(title => MembersOf(pages, pages[title])))
            .DistinctBy(member => member.Name, StringComparer.Ordinal);

    // An object that lost every member to deprecation, such as the attributes of the request that
    // creates a Game Center detail, has nothing left to set.
    private static bool HoldsOnlyDeprecated(Dictionary<string, SpecPage> pages, Member member) =>
        pages.TryGetValue(member.Type, out var page)
        && page.Properties is { Count: > 0 } properties
        && properties.TrueForAll(IsDeprecated);

    private static bool IsDeprecated(Member member) =>
        member.Deprecated || ProseDeprecation.IsMatch(member.Abstract.Text);

    // Looked up through the base classes, or null when no class in the chain declares it.
    private static ConnectProperty? FindProperty(Dictionary<string, ConnectModel> models, ConnectModel model, string wireName)
    {
        for (var current = model; current is not null; current = current.Base is { } name ? models.GetValueOrDefault(name) : null)
        {
            if (current.Properties.TryGetValue(wireName, out var property))
            {
                return property;
            }
        }

        return null;
    }

    // Apple lists a member's values on the member itself, or on the page of the type it names. One it
    // deprecated before the package had it stays out.
    private static List<string> AllowedValues(Dictionary<string, SpecPage> pages, Member member)
    {
        var inline = member.Attributes
            .Where(attribute => attribute.Kind == "allowedValues")
            .SelectMany(attribute => attribute.Values ?? [])
            .ToList();

        if (inline.Count > 0)
        {
            return inline;
        }

        return pages.TryGetValue(member.Type.Trim('[', ']'), out var page)
            ? (page.Values ?? []).Where(value => !value.Deprecated && !ProseDeprecation.IsMatch(value.Abstract.Text)).Select(value => value.Name)
                .Concat(page.Constraints.Where(constraint => constraint.Kind == "allowedValues").SelectMany(constraint => constraint.Values ?? []))
                .Distinct(StringComparer.Ordinal)
                .ToList()
            : [];
    }

    // Apple's nested type titles join their parts with dots, and the package's class names join the
    // same parts without them, with a capital even where Apple's xcodeMetrics has none. A renamed
    // root carries its nested types along; a title whose root a rename took over belongs to a type
    // the package doesn't model.
    private static string? ClassNameFor(string title)
    {
        if (RenamedTypes.TryGetValue(title, out var exact))
        {
            return exact;
        }

        if (AttributesVariant.Match(title) is { Success: true } variant)
        {
            return variant.Groups[1].Value + "Attributes";
        }

        var dot = title.IndexOf('.');
        var root = dot < 0 ? title : title[..dot];
        var nested = dot < 0 ? "" : title[dot..].Replace(".", "");

        if (RenamedTypes.TryGetValue(root, out var renamed))
        {
            return renamed + nested;
        }

        root = char.ToUpperInvariant(root[0]) + root[1..];

        return RenamedTypes.ContainsValue(root) ? null : root + nested;
    }

    private static string Since(string? at) => at is null ? "" : $" in {at}";

    private static string Replacement(string? summary) => string.IsNullOrWhiteSpace(summary) ? "" : $" Apple: \"{summary.Trim()}\"";

    private static string SincePath(SpecSnapshot spec, HashSet<string>? known, string path) =>
        NewOperationsOn(spec, known, path).Any() ? " New in this release." : "";

    // By operation, since Apple also adds a verb to a path it already had.
    private static IEnumerable<Route> NewOperationsOn(SpecSnapshot spec, HashSet<string>? known, string path) =>
        known is null
            ? []
            : spec.OperationsOn(path).Where(route => !spec.Operations[route].Deprecated && !known.Contains(route.ToString()));

    // A bijection only because Apple names every path parameter id and no path carries two: a
    // template with two holes normalizes to something no documented path can equal.
    private static string Normalize(string template)
    {
        var path = PathParameter.Replace(template, "{id}");

        if (!path.StartsWith('/'))
        {
            path = "/" + path;
        }

        return path.Length > 1 && path.EndsWith('/') ? path[..^1] : path;
    }

    private static string SeeAlsoFor(Route route) =>
        DocumentationBase + $"{route.Verb}-{route.Path.TrimStart('/').Replace("{id}", "_id_").Replace("/", "-")}".ToLowerInvariant();

    private static string? LowerVersionSibling(string path, HashSet<string> implementedPaths)
    {
        var match = VersionedPath.Match(path);

        if (!match.Success)
        {
            return null;
        }

        for (var version = int.Parse(match.Groups[1].Value) - 1; version > 0; version--)
        {
            var sibling = $"/v{version}{match.Groups[2].Value}";

            if (implementedPaths.Contains(sibling))
            {
                return sibling;
            }
        }

        return null;
    }

    private static string? Parent(string path)
    {
        var cut = path.LastIndexOf('/');
        return cut > 0 ? path[..cut] : null;
    }

    // Apple's OpenAPI document leaves `deprecated` off some operations its documentation deprecates,
    // every one of 4.4.1's in-app purchase and subscription metadata endpoints among them, so the flag
    // is read from both.
    // Keyed by title, which is the endpoint's route for a REST page and the type's name for a data page.
    private static Dictionary<string, SpecPage> ReadPages(string directory, CheckReport report)
    {
        var pages = new Dictionary<string, SpecPage>(StringComparer.Ordinal);
        var restPages = 0;
        var dataPages = 0;

        foreach (var file in Directory.EnumerateFiles(directory, "*.json").OrderBy(file => file, StringComparer.Ordinal))
        {
            var name = Path.GetFileName(file);
            var isRest = name.StartsWith("rest-", StringComparison.Ordinal);

            if (!isRest && !name.StartsWith("data-", StringComparison.Ordinal))
            {
                continue;
            }

            SpecPage? page;

            try
            {
                page = JsonSerializer.Deserialize<SpecPage>(File.ReadAllText(file), Json.Options);
            }
            catch (JsonException exception)
            {
                report.Failures.Add(new CheckItem("Blind", name, $"unreadable snapshot page: {exception.Message}"));
                continue;
            }

            if (page is null)
            {
                continue;
            }

            if (isRest)
            {
                restPages++;

                foreach (var endpoint in page.Endpoints ?? [])
                {
                    pages[new Route(endpoint.Method.ToUpperInvariant(), Normalize(endpoint.Path)).ToString()] = page;
                }
            }
            else
            {
                dataPages++;
                pages[page.Title] = page;
            }
        }

        foreach (var page in pages.Values)
        {
            foreach (var title in (page.InheritsFrom ?? []).Where(title => !pages.ContainsKey(title)))
            {
                report.Failures.Add(new CheckItem("Blind", page.Title, $"inherits from {title}, which has no page, so its members go unseen."));
            }
        }

        // Without either kind, every deprecation Apple states only in its documentation goes unseen.
        if (restPages == 0)
        {
            report.Failures.Add(new CheckItem("Blind", $"spec/{Framework}", "holds no REST endpoint pages; run `sync` before `check`."));
        }

        if (dataPages == 0)
        {
            report.Failures.Add(new CheckItem("Blind", $"spec/{Framework}", "holds no data type pages; run `sync` before `check`."));
        }

        return pages;
    }

    private static void MergeDeprecations(SpecSnapshot spec, Dictionary<string, SpecPage> pages)
    {
        foreach (var (route, operation) in spec.Operations.ToList())
        {
            if (pages.TryGetValue(route.ToString(), out var page) && page.Deprecated is { } deprecation)
            {
                spec.Operations[route] = operation with
                {
                    Deprecated = true,
                    DeprecatedAt = deprecation.At,
                    Summary = deprecation.Summary?.Text
                };
            }
        }
    }

    // The documentation leaves the flag off some members that the OpenAPI document deprecates. The
    // `appStoreState` of an App Store version is one.
    private static void MergeMemberDeprecations(JsonElement root, Dictionary<string, SpecPage> pages)
    {
        if (!root.TryGetProperty("components", out var components) || !components.TryGetProperty("schemas", out var schemas))
        {
            return;
        }

        foreach (var schema in schemas.EnumerateObject())
        {
            MergeMemberDeprecations(schema.Name, schema.Value, pages);
        }
    }

    // Apple titles the page of a nested object after its path: `AppStoreVersion.Attributes`.
    private static void MergeMemberDeprecations(string title, JsonElement schema, Dictionary<string, SpecPage> pages)
    {
        if (!schema.TryGetProperty("properties", out var properties))
        {
            return;
        }

        foreach (var property in properties.EnumerateObject())
        {
            if (property.Value.TryGetProperty("deprecated", out var flag)
                && flag.ValueKind == JsonValueKind.True
                && pages.TryGetValue(title, out var page)
                && page.Properties?.Find(member => member.Name == property.Name) is { } deprecated)
            {
                deprecated.Deprecated = true;
            }

            var nested = property.Value.TryGetProperty("items", out var items) ? items : property.Value;
            MergeMemberDeprecations($"{title}.{char.ToUpperInvariant(property.Name[0])}{property.Name[1..]}", nested, pages);
        }
    }

    private static SpecSnapshot ReadSpec(JsonElement root, JsonElement paths)
    {
        var spec = new SpecSnapshot
        {
            Version = root.TryGetProperty("info", out var info) && info.TryGetProperty("version", out var version)
                ? version.GetString() ?? "unversioned"
                : "unversioned"
        };

        foreach (var path in paths.EnumerateObject())
        {
            spec.Paths.Add(path.Name);

            foreach (var operation in path.Value.EnumerateObject().Where(entry => Array.IndexOf(HttpVerbs, entry.Name) >= 0))
            {
                var identifier = operation.Value.TryGetProperty("operationId", out var id) ? id.GetString() ?? "" : "";
                var deprecated = operation.Value.TryGetProperty("deprecated", out var flag) && flag.ValueKind == JsonValueKind.True;
                var route = new Route(operation.Name.ToUpperInvariant(), path.Name);

                spec.Operations[route] = new SpecOperation(identifier, deprecated, null, null);

                if (!spec.ByPath.TryGetValue(path.Name, out var routes))
                {
                    spec.ByPath[path.Name] = routes = [];
                }

                routes.Add(route);
            }
        }

        return spec;
    }

    // Without it every gap reads as pre-existing, so the run stays green on the release that added
    // one. That is the check going blind, which is a failure here exactly as it is on the server side.
    private static ConnectBaseline? LoadBaseline(SpecPaths paths, CheckReport report, bool updating)
    {
        var file = paths.ConnectBaselineFile;
        var name = $"spec/{Path.GetFileName(file)}";

        if (!File.Exists(file))
        {
            if (!updating)
            {
                report.Failures.Add(new CheckItem("Blind", name,
                    $"no committed baseline, so a route Apple just added cannot be told from one long skipped; write one with `check {UpdateFlag}` and commit it."));
            }

            return null;
        }

        try
        {
            var baseline = JsonSerializer.Deserialize<ConnectBaseline>(File.ReadAllText(file));

            if (baseline is not null)
            {
                return baseline;
            }

            report.Failures.Add(new CheckItem("Blind", name,
                $"the baseline holds no object; rewrite it with `check {UpdateFlag}`."));
        }
        catch (JsonException exception)
        {
            report.Failures.Add(new CheckItem("Blind", name,
                $"the baseline will not parse ({exception.Message}); rewrite it with `check {UpdateFlag}`."));
        }

        return null;
    }

    // The specification's own routes at the pinned version are what tell "new in this release"
    // apart from "always existed, we chose not to"; without them every run reports the same 807.
    private static void WriteBaseline(SpecPaths paths, CheckReport report, SpecSnapshot spec, Dictionary<Route, ConnectCall> implemented)
    {
        var baseline = new ConnectBaseline
        {
            SpecVersion = spec.Version,
            Implemented = implemented
                .OrderBy(pair => pair.Key.Path, StringComparer.Ordinal)
                .ThenBy(pair => pair.Key.Verb, StringComparer.Ordinal)
                .Select(pair => new ConnectBaselineEndpoint
                {
                    Verb = pair.Key.Verb,
                    Path = pair.Key.Path,
                    Method = pair.Value.Method
                })
                .ToList(),
            SpecOperations = spec.Operations.Keys
                .Select(route => route.ToString())
                .OrderBy(route => route, StringComparer.Ordinal)
                .ToList()
        };

        var file = paths.ConnectBaselineFile;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, JsonSerializer.Serialize(baseline, Json.Options) + "\n", new UTF8Encoding(false));

        report.Notes.Add($"rewrote spec/{Path.GetFileName(file)}: {baseline.Implemented.Count} implemented routes, {baseline.SpecOperations.Count} documented at {spec.Version}.");
    }

    private readonly record struct Route(string Verb, string Path)
    {
        public override string ToString() => $"{Verb} {Path}";
    }

    private readonly record struct SpecOperation(string OperationId, bool Deprecated, string? DeprecatedAt, string? Summary);

    private sealed class SpecSnapshot
    {
        public required string Version { get; init; }
        public Dictionary<Route, SpecOperation> Operations { get; init; } = [];
        public HashSet<string> Paths { get; init; } = new(StringComparer.Ordinal);

        public Dictionary<string, List<Route>> ByPath { get; init; } = new(StringComparer.Ordinal);

        public IEnumerable<Route> OperationsOn(string path) =>
            ByPath.TryGetValue(path, out var routes) ? routes : [];

        public bool IsLive(string path) =>
            OperationsOn(path).Any(route => !Operations[route].Deprecated);
    }

    private sealed class ConnectBaseline
    {
        [JsonPropertyName("specVersion")] public string SpecVersion { get; set; } = "";

        [JsonPropertyName("implemented")] public List<ConnectBaselineEndpoint> Implemented { get; set; } = [];

        [JsonPropertyName("specOperations")] public List<string> SpecOperations { get; set; } = [];
    }

    private sealed class ConnectBaselineEndpoint
    {
        [JsonPropertyName("verb")] public string Verb { get; set; } = "";
        [JsonPropertyName("path")] public string Path { get; set; } = "";
        [JsonPropertyName("method")] public string Method { get; set; } = "";
    }
}
