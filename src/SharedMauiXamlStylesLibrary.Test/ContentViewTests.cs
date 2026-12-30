using AndreasReitberger.Shared.ContentViews;
using AndreasReitberger.Shared.Test.Helpers;
using System.Reflection;

namespace AndreasReitberger.Shared.Test;

public class ContentViewTests
{
    static readonly Assembly[] assemblies =
    [
        typeof(DefaultTheme).Assembly,
        typeof(Syncfusion.DefaultTheme).Assembly,
        typeof(Syncfusion.Toolkit.DefaultTheme).Assembly,
    ];

    static IEnumerable<Type> ContentViewTypes() =>
        assemblies.SelectMany(a => a.GetExportedTypes()).Where(t => t.IsSubclassOf(typeof(ContentView)) && !t.IsAbstract);

    static IEnumerable<Type> BindableTypes() =>
        assemblies.SelectMany(a => a.GetExportedTypes()).Where(t => t.IsSubclassOf(typeof(BindableObject)));

    [TestCaseSource(nameof(ContentViewTypes))]
    public void ContentViewLoads(Type type)
    {
        // The content views of the core library have to work without the Syncfusion themes
        if (type.Assembly == typeof(DefaultTheme).Assembly)
            TestThemes.Use(new DefaultTheme());
        else
            TestThemes.UseAll();
        Assert.That(() => Activator.CreateInstance(type), Throws.Nothing);
    }

    [TestCaseSource(nameof(BindableTypes))]
    public void BindablePropertiesUseTheirOwnName(Type type)
    {
        string[] wrong =
        [
            .. from field in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly)
               where field.FieldType == typeof(BindableProperty) && !field.IsDefined(typeof(ObsoleteAttribute))
               let property = (BindableProperty)field.GetValue(null)!
               where field.Name != $"{property.PropertyName}Property" && !IsAlias(type, field, property)
               select $"{field.Name} is registered as {property.PropertyName}"
        ];
        Assert.That(wrong, Is.Empty);
    }

    // A second field for the same property, like EnhancedListView.FilterObjectProperty
    static bool IsAlias(Type type, FieldInfo field, BindableProperty property) =>
        type.GetField($"{property.PropertyName}Property") is FieldInfo original && original != field && ReferenceEquals(original.GetValue(null), property);

    [Test]
    public void BiometricAuthContentViewShowsTheIcon()
    {
        TestThemes.Use(new DefaultTheme());
        BiometricAuthContentView view = new() { AuthButtonIconText = "A" };
        Button button = Find<Button>(view)!;
        Assert.That((button.ImageSource as FontImageSource)?.Glyph, Is.EqualTo("A"));
    }

    static T? Find<T>(IVisualTreeElement element) where T : class =>
        element as T ?? element.GetVisualChildren().Select(Find<T>).FirstOrDefault(found => found is not null);
}
