using System.Collections;
using System.Reflection;

namespace StjTokenKit;

internal static class DynamicPathNavigator
{
    public static bool TrySelect(object? root, string path, bool ignoreCase, out object? value)
    {
        ArgumentNullException.ThrowIfNull(path);
        return TrySelect(root, path.AsSpan(), ignoreCase, out value, path);
    }

    private static bool TrySelect(object? root, ReadOnlySpan<char> path, bool ignoreCase, out object? value, string originalPath)
    {
        if (path.Length == 0)
        {
            value = root;
            return true;
        }

        var current = root;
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
                        if (!TryGetMemberValue(current, propertyName, ignoreCase, out current))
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
                        if (!TryGetIndexedValue(current, arrayIndex, out current))
                        {
                            foundMissing = true;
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
                    if (!TryGetMemberValue(current, propertyName, ignoreCase, out current))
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
            value = null;
            return false;
        }

        value = current;
        return true;
    }

    private static bool TryGetMemberValue(object? current, string propertyName, bool ignoreCase, out object? value)
    {
        if (current is null)
        {
            value = null;
            return false;
        }

        if (current is IDictionary<string, object?> genericDictionary)
        {
            if (!ignoreCase)
            {
                return genericDictionary.TryGetValue(propertyName, out value);
            }

            foreach (var pair in genericDictionary)
            {
                if (string.Equals(pair.Key, propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    value = pair.Value;
                    return true;
                }
            }

            value = null;
            return false;
        }

        if (current is IDictionary dictionary)
        {
            if (!ignoreCase && dictionary.Contains(propertyName))
            {
                value = dictionary[propertyName];
                return true;
            }

            foreach (DictionaryEntry entry in dictionary)
            {
                if (entry.Key is string key && string.Equals(key, propertyName, ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = null;
            return false;
        }

        var flags = BindingFlags.Instance | BindingFlags.Public;

        if (ignoreCase)
        {
            flags |= BindingFlags.IgnoreCase;
        }

        var type = current.GetType();
        var property = type.GetProperty(propertyName, flags);

        if (property is not null && property.GetIndexParameters().Length == 0)
        {
            value = property.GetValue(current);
            return true;
        }

        var field = type.GetField(propertyName, flags);

        if (field is not null)
        {
            value = field.GetValue(current);
            return true;
        }

        value = null;
        return false;
    }

    private static bool TryGetIndexedValue(object? current, int index, out object? value)
    {
        if (current is null)
        {
            value = null;
            return false;
        }

        if (current is IList list)
        {
            if (index < 0 || index >= list.Count)
            {
                value = null;
                return false;
            }

            value = list[index];
            return true;
        }

        // Fallback for IReadOnlyList<T> and other indexable types that don't implement IList.
        // Scan the concrete type for a public int indexer + a Count or Length property.
        var concreteType = current.GetType();
        var indexer = concreteType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(static p =>
            {
                var ip = p.GetIndexParameters();
                return ip.Length == 1 && ip[0].ParameterType == typeof(int);
            });

        if (indexer is not null)
        {
            var countProp = concreteType.GetProperty("Count", BindingFlags.Public | BindingFlags.Instance)
                         ?? concreteType.GetProperty("Length", BindingFlags.Public | BindingFlags.Instance);
            if (countProp is not null)
            {
                var count = (int)countProp.GetValue(current)!;
                if (index < 0 || index >= count)
                {
                    value = null;
                    return false;
                }

                value = indexer.GetValue(current, [index]);
                return true;
            }
        }

        value = null;
        return false;
    }

    private static ArgumentException CreateInvalidPathException(string path) =>
        new($"The JSON path '{path}' is not valid.", nameof(path));
}
