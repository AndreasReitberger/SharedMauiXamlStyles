# Getting started
Open the `MauiProgram.cs` file and add `InitializeSharedMauiStyles()`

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
        .InitializeSharedMauiStyles();  // <== Add this line

    return builder.Build();
}
```

To add the Styles and Colors to your app theme, you can merge the `ResourceDictionary` at your App.xaml page.

```xaml
<?xml version = "1.0" encoding = "UTF-8" ?>
<Application
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    xmlns:local="clr-namespace:SharedMauiXamlStylesLibrary.SampleApp"     
    
    xmlns:shared="clr-namespace:AndreasReitberger.Shared;assembly=SharedMauiXamlStylesLibrary"
    xmlns:themes="clr-namespace:SharedMauiXamlStylesLibrary.SampleApp.Themes"
    
    x:Class="SharedMauiXamlStylesLibrary.SampleApp.App"
    >
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>
                <!-- Library -->
                <shared:DefaultTheme />

                <!-- your own stuff, the last dictionary wins -->
                <ResourceDictionary Source="/Themes/DefaultColors.xaml" />
            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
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

# Style keys
https://github.com/AndreasReitberger/SharedMauiXamlStyles/blob/main/docs/style-keys.md
