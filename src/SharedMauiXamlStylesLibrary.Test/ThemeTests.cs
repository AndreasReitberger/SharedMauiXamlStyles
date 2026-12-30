using AndreasReitberger.Shared.Test.Helpers;

namespace AndreasReitberger.Shared.Test;

public class ThemeTests
{
    // Can't be created without a platform
    static readonly HashSet<string> needsPlatform = ["Syncfusion.Maui.Calendar.SfCalendar"];

    // The states that MAUI and Syncfusion apply. A typo would never be applied and stay unnoticed.
    static readonly HashSet<string> visualStates =
    [
        "Normal", "Disabled", "Focused", "Selected", "PointerOver", "Pressed", "Error",
        "On", "Off", "IsChecked", "Checked", "Unchecked", "Intermediate",
        "Default", "Expanded", "Collapsed",
        "DefaultItem", "CurrentItem", "PreviousItem", "NextItem",
        "TitleBarTitleActive", "TitleBarTitleInactive",
    ];

    static readonly Func<ResourceDictionary>[] themes =
    [
        () => new DefaultTheme(),
        () => new MinimalisticTheme(),
        () => new Syncfusion.DefaultTheme(),
        () => new Syncfusion.MinimalisticTheme(),
        () => new Syncfusion.Toolkit.DefaultTheme(),
        () => new Syncfusion.Toolkit.MinimalisticTheme(),
    ];

    [TestCaseSource(nameof(themes))]
    public void EachThemeLoadsWithTheCoreTheme(Func<ResourceDictionary> create)
    {
        Application app = TestThemes.Use(new DefaultTheme());
        Assert.That(() => app.Resources.MergedDictionaries.Add(create()), Throws.Nothing);
        Assert.That(app.Resources.TryGetValue("PrimaryColor", out _), Is.True);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void AllTemplatesCreateTheirContent(bool withSyncfusion)
    {
        Application app = withSyncfusion ? TestThemes.UseAll() : TestThemes.Use(new DefaultTheme());
        List<string> errors = [];
        int count = 0;
        foreach ((string key, DataTemplate template) in TestThemes.Resources<DataTemplate>(app.Resources))
        {
            count++;
            try
            {
                template.CreateContent();
            }
            catch (Exception ex)
            {
                errors.Add($"{key}: {TestThemes.Message(ex)}");
            }
        }
        Assert.That(count, Is.GreaterThan(0));
        Assert.That(errors, Is.Empty);
    }

    [TestCase(true, AppTheme.Light)]
    [TestCase(true, AppTheme.Dark)]
    [TestCase(false, AppTheme.Light)]
    [TestCase(false, AppTheme.Dark)]
    public void AllStylesCanBeApplied(bool withSyncfusion, AppTheme theme)
    {
        Application app = withSyncfusion ? TestThemes.UseAll() : TestThemes.Use(new DefaultTheme());
        app.UserAppTheme = theme;
        List<string> errors = [];
        int count = 0;
        foreach ((string key, Style style) in TestThemes.Resources<Style>(app.Resources))
        {
            if (style.TargetType.IsAbstract || needsPlatform.Contains(style.TargetType.FullName!)) continue;
            try
            {
                if (Activator.CreateInstance(style.TargetType) is not StyleableElement element) continue;
                count++;
                element.Style = style;
            }
            catch (Exception ex)
            {
                errors.Add($"{key}: {TestThemes.Message(ex)}");
            }
        }
        Assert.That(count, Is.GreaterThan(0));
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void AllVisualStatesHaveAKnownName()
    {
        Application app = TestThemes.UseAll();
        string[] unknown =
        [
            .. from style in TestThemes.Resources<Style>(app.Resources)
               from setter in style.Value.Setters
               where setter.Value is VisualStateGroupList
               from visualStateGroup in (VisualStateGroupList)setter.Value
               from state in visualStateGroup.States
               where !visualStates.Contains(state.Name)
               select $"{style.Key}: {state.Name}"
        ];
        Assert.That(unknown, Is.Empty);
    }

    [Test]
    public void SharedDictionariesAreCreatedOnce()
    {
        Application app = TestThemes.UseAll();
        string[] duplicates =
        [
            .. from dictionary in TestThemes.Dictionaries(app.Resources)
               let type = dictionary.GetType()
               where type != typeof(ResourceDictionary)
               group dictionary by type into instances
               where instances.Count() > 1
               select $"{instances.Count()} x {instances.Key}"
        ];
        Assert.That(duplicates, Is.Empty);
    }

    [TestCase("Style.Core.Editor.Default")]
    [TestCase("Style.Core.Editor.Transparent")]
    [TestCase("Style.Core.BorderlessEditor.Default")]
    [TestCase("Style.Core.BorderlessEditor.Transparent")]
    public void EditorsGrowWithTheText(string key)
    {
        Style style = TestThemes.Resources<Style>(TestThemes.UseAll().Resources).First(entry => entry.Key == key).Value;
        Editor editor = (Editor)Activator.CreateInstance(style.TargetType)!;
        editor.Style = style;
        Assert.That(editor.AutoSize, Is.EqualTo(EditorAutoSizeOption.TextChanges));
    }
}
