using System.Reflection;

namespace AndreasReitberger.Shared.Test.Helpers;

/// <summary>
/// Creates the themes and lists what is inside.
/// </summary>
static class TestThemes
{
    // Dictionaries with a Source aren't part of MergedDictionaries
    static readonly FieldInfo mergedInstance = typeof(ResourceDictionary).GetField("_mergedInstance", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("MAUI renamed ResourceDictionary._mergedInstance");

    public static Application Use(params ResourceDictionary[] themes)
    {
        Application app = new();
        Application.Current = app;
        foreach (ResourceDictionary theme in themes)
            app.Resources.MergedDictionaries.Add(theme);
        return app;
    }

    public static Application UseAll() => Use(new DefaultTheme(), new Syncfusion.DefaultTheme(), new Syncfusion.Toolkit.DefaultTheme());

    /// <summary>
    /// All dictionaries, the same instance is returned once.
    /// </summary>
    public static IEnumerable<ResourceDictionary> Dictionaries(ResourceDictionary root)
    {
        HashSet<ResourceDictionary> visited = new(ReferenceEqualityComparer.Instance);
        Stack<ResourceDictionary> open = new([root]);
        while (open.TryPop(out ResourceDictionary? dictionary))
        {
            if (!visited.Add(dictionary)) continue;
            yield return dictionary;
            if (mergedInstance.GetValue(dictionary) is ResourceDictionary merged)
                open.Push(merged);
            foreach (ResourceDictionary child in dictionary.MergedDictionaries)
                open.Push(child);
        }
    }

    public static IEnumerable<(string Key, T Value)> Resources<T>(ResourceDictionary root) =>
        from dictionary in Dictionaries(root)
        from entry in dictionary
        where entry.Value is T
        select (entry.Key, (T)entry.Value);

    public static string Message(Exception exception)
    {
        while (exception.InnerException is not null)
            exception = exception.InnerException;
        return $"{exception.GetType().Name}: {exception.Message}";
    }
}
