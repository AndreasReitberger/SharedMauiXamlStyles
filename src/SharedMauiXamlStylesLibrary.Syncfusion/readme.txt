# Important
This is an addon of our `SharedMauiXamlStyles` library (https://github.com/AndreasReitberger/SharedMauiXamlStyles).
The core package is installed with it.

# Getting started
Open the `MauiProgram.cs` file and add `InitializeSharedSyncfusionStyles()`. It also calls `InitializeSharedMauiStyles()`

```csharp
public static MauiApp CreateMauiApp()
{
    MauiAppBuilder builder = MauiApp.CreateBuilder();
    builder
        .UseMauiApp<App>()
        .UseMauiCommunityToolkit()
        .ConfigureFonts(fonts =>
        {
            // Your custom used fonts
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
        })
        // Initializes the library
        .InitializeSharedSyncfusionStyles();  // <== Add this line

    return builder.Build();
}
```

To add the Styles and Colors to your app theme, you can merge the `ResourceDictionary` at your App.xaml page.

```xaml
xmlns:shared="clr-namespace:AndreasReitberger.Shared;assembly=SharedMauiXamlStylesLibrary"
xmlns:syncfusion="clr-namespace:AndreasReitberger.Shared.Syncfusion;assembly=SharedMauiXamlStylesLibrary.Syncfusion"

    <ResourceDictionary.MergedDictionaries>
        <!-- Library -->
        <shared:DefaultTheme />
        <syncfusion:DefaultTheme />

        <!-- your own stuff -->
        <ResourceDictionary Source="/Themes/DefaultColors.xaml" />
    </ResourceDictionary.MergedDictionaries>
```

For further instructions or issues, please visit the project page on github.
https://github.com/AndreasReitberger/SharedMauiXamlStyles

# Important update notice
Since 1.3.5 the icons come from the `IconFont.Maui.*` packages, the namespace `AndreasReitberger.Shared.FontIcons` is gone.
Please follow the migration guide:
https://github.com/AndreasReitberger/SharedMauiXamlStyles/blob/main/docs/migration.md

# Icons
Every icon font has its own class and its own styles. The end of the style key says which font it uses.

* `.MaterialDesign` (Pictogrammers): {x:Static icons:MaterialDesignWebIcons.{IconName}}
  xmlns:icons="clr-namespace:IconFont.Maui.MaterialDesignWebIcons;assembly=IconFont.Maui.MaterialDesignWebIcons"
* `.MaterialDesignIcon` (Google): {x:Static google:MaterialDesignIconsOutlinedRegular.{IconName}}
  xmlns:google="clr-namespace:IconFont.Maui.MaterialDesignIcons;assembly=IconFont.Maui.MaterialDesignIcons"
* `.TablerIcon` (labels), `.TablerIcons` (buttons): {x:Static tabler:TablerIconsRegular.{IconName}}
  xmlns:tabler="clr-namespace:IconFont.Maui.TablerIcons;assembly=IconFont.Maui.TablerIcons"
* Syncfusion: {x:Static syncfusionIcons:SyncfusionIcons.{IconName}} with FontFamily="UIFontIcons"
  xmlns:syncfusionIcons="clr-namespace:AndreasReitberger.Shared.Syncfusion.FontIcons;assembly=SharedMauiXamlStylesLibrary.Syncfusion"

# Style keys
https://github.com/AndreasReitberger/SharedMauiXamlStyles/blob/main/docs/style-keys.md
