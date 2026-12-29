using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AppleSpec;

// Every link to Apple's documentation has to be a page in spec/, except StoreKit's and Xcode's, which
// aren't there. Apple redirects some old addresses and shows an error for the rest, which only a reader
// who follows the link would find out.
public static class LinkCheck
{
    private static readonly Regex Link = new(@"https?://developer\.apple\.com/documentation/([^\s""<>)]+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly string[] OutsideSpec = ["StoreKit/", "Xcode/"];

    public static CheckReport Run(SpecPaths paths)
    {
        var report = new CheckReport { Title = "Links" };
        var slugs = ReadSlugs(paths, report);
        var compared = 0;

        foreach (var file in SourceFiles(paths))
        {
            foreach (var link in Link.Matches(File.ReadAllText(file)).Where(link => !OutsideSpec.Any(framework => link.Groups[1].Value.StartsWith(framework, StringComparison.OrdinalIgnoreCase))))
            {
                compared++;

                if (!slugs.Contains(link.Groups[1].Value))
                {
                    report.Failures.Add(new CheckItem("Dead link", Path.GetRelativePath(paths.RepoRoot, file), $"links to {link.Value}, which is no page in spec/."));
                }
            }
        }

        if (compared == 0)
        {
            report.Failures.Add(new CheckItem("Blind", "src", "no link to Apple's documentation was found in either package."));
        }

        report.Notes.Add($"{compared} links to Apple's documentation were compared against the pages in spec/.");

        return report;
    }

    // Apple's addresses ignore case.
    private static HashSet<string> ReadSlugs(SpecPaths paths, CheckReport report)
    {
        var slugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var file in Directory.EnumerateDirectories(paths.SpecDir)
            .SelectMany(directory => Directory.EnumerateFiles(directory, "*.json"))
            .Where(file => Path.GetFileName(file) != "openapi.json"))
        {
            try
            {
                if (JsonSerializer.Deserialize<SpecPage>(File.ReadAllText(file), Json.Options) is { } page)
                {
                    slugs.Add(page.Slug);
                }
            }
            catch (JsonException exception)
            {
                report.Failures.Add(new CheckItem("Blind", Path.GetFileName(file), $"unreadable snapshot page: {exception.Message}"));
            }
        }

        return slugs;
    }

    private static IEnumerable<string> SourceFiles(SpecPaths paths) =>
        Directory.EnumerateFiles(paths.SourceDir, "*.*", SearchOption.AllDirectories)
            .Where(file => Path.GetExtension(file) is ".cs" or ".md")
            .Where(file => !Path.GetRelativePath(paths.SourceDir, file).Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
            .OrderBy(file => file, StringComparer.Ordinal);
}
