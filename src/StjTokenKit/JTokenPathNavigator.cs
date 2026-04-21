using Newtonsoft.Json.Linq;

namespace StjTokenKit;

internal static class JTokenPathNavigator
{
    public static bool TrySelect(JToken token, string path, out JToken? value)
    {
        ArgumentNullException.ThrowIfNull(token);
        ArgumentNullException.ThrowIfNull(path);
        return TrySelect(token, path.AsSpan(), out value, path);
    }

    private static bool TrySelect(JToken token, ReadOnlySpan<char> path, out JToken? value, string originalPath)
    {
        if (path.Length == 0)
        {
            value = token;
            return true;
        }

        var current = token;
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

                    var propertyName = path.Slice(start, index - start).ToString();
                    index++;

                    if (index >= path.Length || path[index] != ']') throw CreateInvalidPathException(originalPath);
                    index++;

                    if (!foundMissing)
                    {
                        if (current is null || current.Type != JTokenType.Object)
                        {
                            foundMissing = true;
                        }
                        else
                        {
                            current = current[propertyName];
                            if (current is null)
                            {
                                foundMissing = true;
                            }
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
                        if (current is null || current.Type != JTokenType.Array)
                        {
                            foundMissing = true;
                        }
                        else
                        {
                            var array = (JArray)current;
                            if (arrayIndex < 0 || arrayIndex >= array.Count)
                            {
                                foundMissing = true;
                            }
                            else
                            {
                                current = array[arrayIndex];
                            }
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

                var propertyName = path.Slice(start, index - start).ToString();

                if (!foundMissing)
                {
                    if (current is null || current.Type != JTokenType.Object)
                    {
                        foundMissing = true;
                    }
                    else
                    {
                        current = current[propertyName];
                        if (current is null)
                        {
                            foundMissing = true;
                        }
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
            value = null;
            return false;
        }

        value = current;
        return true;
    }

    private static ArgumentException CreateInvalidPathException(string path) =>
        new($"The JSON path '{path}' is not valid.", nameof(path));
}
