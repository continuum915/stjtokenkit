using System.Text.Json;

namespace StjTokenKit;

internal static class JsonPathNavigator
{
    public static bool TrySelect(JsonElement element, string path, out JsonElement value)
    {
        ArgumentNullException.ThrowIfNull(path);
        return TrySelect(element, path.AsSpan(), out value, path);
    }

    private static bool TrySelect(JsonElement element, ReadOnlySpan<char> path, out JsonElement value, string originalPath)
    {
        if (path.Length == 0)
        {
            value = element;
            return true;
        }

        var current = element;
        var index = 0;
        bool foundMissing = false;

        while (index < path.Length)
        {
            char c = path[index];

            if (c == '.')
            {
                if (index == 0 || index + 1 >= path.Length || path[index + 1] == '.' || path[index + 1] == '[')
                {
                    throw CreateInvalidPathException(originalPath);
                }
                index++;
                continue;
            }

            if (c == '[')
            {
                index++;
                if (index >= path.Length) throw CreateInvalidPathException(originalPath);

                if (path[index] == '\'' || path[index] == '\"')
                {
                    char quote = path[index];
                    index++;
                    var start = index;
                    while (index < path.Length && path[index] != quote)
                    {
                        index++;
                    }

                    if (index >= path.Length || path[index] != quote) throw CreateInvalidPathException(originalPath);

                    var propertyName = path.Slice(start, index - start);
                    index++;

                    if (index >= path.Length || path[index] != ']') throw CreateInvalidPathException(originalPath);
                    index++;

                    if (!foundMissing)
                    {
                        if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(propertyName, out current))
                        {
                            foundMissing = true;
                        }
                    }
                }
                else if (char.IsDigit(path[index]))
                {
                    var start = index;
                    while (index < path.Length && char.IsDigit(path[index]))
                    {
                        index++;
                    }

                    if (index >= path.Length || path[index] != ']') throw CreateInvalidPathException(originalPath);

                    if (!int.TryParse(path.Slice(start, index - start), out var arrayIndex))
                    {
                        throw CreateInvalidPathException(originalPath);
                    }
                    index++;

                    if (!foundMissing)
                    {
                        if (current.ValueKind != JsonValueKind.Array || arrayIndex < 0 || arrayIndex >= current.GetArrayLength())
                        {
                            foundMissing = true;
                        }
                        else
                        {
                            current = current[arrayIndex];
                        }
                    }
                }
                else
                {
                    throw CreateInvalidPathException(originalPath);
                }
            }
            else
            {
                var start = index;
                while (index < path.Length && path[index] != '.' && path[index] != '[')
                {
                    index++;
                }

                if (index == start) throw CreateInvalidPathException(originalPath);

                var propertyName = path.Slice(start, index - start);

                if (!foundMissing)
                {
                    if (current.ValueKind != JsonValueKind.Object || !current.TryGetProperty(propertyName, out current))
                    {
                        foundMissing = true;
                    }
                }
            }

            if (index < path.Length && path[index] == '.' && index + 1 == path.Length)
            {
                throw CreateInvalidPathException(originalPath);
            }
        }

        if (foundMissing)
        {
            value = default;
            return false;
        }

        value = current;
        return true;
    }

    private static ArgumentException CreateInvalidPathException(string path) =>
        new($"The JSON path '{path}' is not valid.", nameof(path));
}
