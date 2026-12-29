using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Enjna.AppStoreServerLibrary;

// The compiler builds one from $"/v1/apps/{appId}", so every ID in a path is escaped. Without that, an
// ID that comes from a user could reach another endpoint.
[InterpolatedStringHandler]
internal sealed class RequestPath
{
    private readonly StringBuilder _path;

    public RequestPath(int literalLength, int formattedCount) => _path = new StringBuilder(literalLength);

    private RequestPath(string path) => _path = new StringBuilder(path);

    public static implicit operator RequestPath(string path) => new(path);

    public void AppendLiteral(string value) => _path.Append(value);

    public void AppendFormatted(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        // Uri resolves these even when they are escaped.
        if (value is "." or "..")
        {
            throw new ArgumentException($"\"{value}\" isn't an ID.");
        }

        // Only what could end the segment, and the spaces that Uri trims from the end, so an ID such as
        // A:_1 stays as Apple wrote it.
        foreach (var character in value)
        {
            if (character is <= ' ' or '/' or '\\' or '?' or '#' or '%')
            {
                _path.Append(Uri.HexEscape(character));
            }
            else
            {
                _path.Append(character);
            }
        }
    }

    public override string ToString() => _path.ToString();
}
