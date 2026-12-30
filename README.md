# About
This project is a shared style library for .NET MAUI applications containing recurring styles for
core controls and for the Syncfusion .NET MAUI controls (https://www.syncfusion.com/maui-controls).

This project bases on the SharedXamarinXamlStyles (https://github.com/AndreasReitberger/SharedXamarinXamlStyles)

# Support me
If you want to support me, you can order over following affilate links (I'll get a small share from your purchase from the corresponding store).

- Prusa: http://www.prusa3d.com/#a_aid=AndreasReitberger *
- Jake3D: https://tidd.ly/3x9JOBp * 
- Amazon: https://amzn.to/2Z8PrDu *
- Coinbase: https://advanced.coinbase.com/join/KTKSEBP * (10€ in BTC for you if you open an account)
- TradeRepublic: https://refnocode.trade.re/wfnk80zm * (10€ in stocks for you if you open an account)

(*) Affiliate link
Thank you very much for supporting me!

# Nugets
Get the latest version from nuget.org<br>

| Package                             | Nuget  | Downloads |
| ----------------------------------- |:-----:| -------:|
| SharedMauiXamlStyles                | [![NuGet](https://img.shields.io/nuget/v/SharedMauiXamlStylesLibrary.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/SharedMauiXamlStylesLibrary/)   | [![NuGet](https://img.shields.io/nuget/dt/SharedMauiXamlStylesLibrary.svg)](https://www.nuget.org/packages/SharedMauiXamlStylesLibrary)      |
| SharedMauiXamlStyles.Syncfusion     | [![NuGet](https://img.shields.io/nuget/v/SharedMauiXamlStylesLibrary.Syncfusion.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/SharedMauiXamlStylesLibrary.Syncfusion/)   | [![NuGet](https://img.shields.io/nuget/dt/SharedMauiXamlStylesLibrary.Syncfusion.svg)](https://www.nuget.org/packages/SharedMauiXamlStylesLibrary.Syncfusion)      |
| SharedMauiXamlStyles.Syncfusion.Toolkit (free)     | [![NuGet](https://img.shields.io/nuget/v/SharedMauiXamlStylesLibrary.Syncfusion.Toolkit.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/SharedMauiXamlStylesLibrary.Syncfusion.Toolkit/)   | [![NuGet](https://img.shields.io/nuget/dt/SharedMauiXamlStylesLibrary.Syncfusion.Toolkit.svg)](https://www.nuget.org/packages/SharedMauiXamlStylesLibrary.Syncfusion.Toolkit)      |

# Migration
Since 1.3.5 the icons come from the `IconFont.Maui.*` packages, the namespace `AndreasReitberger.Shared.FontIcons` is gone.
Read the [migration guide](https://github.com/AndreasReitberger/SharedMauiXamlStyles/blob/main/docs/migration.md) before you update from an older version.

# Getting started
Add `InitializeSharedMauiStyles()` to the `MauiAppBuilder`. It registers all fonts of the library, you don't have to add them to your app.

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

The extension packages have their own function, which also calls `InitializeSharedMauiStyles()`:

| Package                                          | Function                                    | Namespace                                              |
| ------------------------------------------------ | ------------------------------------------- | ------------------------------------------------------ |
| `SharedMauiXamlStylesLibrary`                    | `InitializeSharedMauiStyles()`              | `AndreasReitberger.Shared.Hosting`                     |
| `SharedMauiXamlStylesLibrary.Syncfusion`         | `InitializeSharedSyncfusionStyles()`        | `AndreasReitberger.Shared.Syncfusion.Hosting`          |
| `SharedMauiXamlStylesLibrary.Syncfusion.Toolkit` | `InitializeSharedSyncfusionToolkitStyles()` | `AndreasReitberger.Shared.Syncfusion.Toolkit.Hosting`  |

## Fonts

| Font                                  | From                                     | `FontFamily`                                                                    |
| ------------------------------------- | ---------------------------------------- | ------------------------------------------------------------------------------- |
| Montserrat                            | this library                             | `MontserratRegular`, `MontserratMedium`, `MontserratSemiBold`, `MontserratBold` |
| Material Design Icons (Pictogrammers) | `IconFont.Maui.MaterialDesignWebIcons`   | `MaterialDesignWebIcons.FontFamily`                                             |
| Material Design Icons (Google)        | `IconFont.Maui.MaterialDesignIcons`      | `MaterialDesignIconsOutlinedRegular.FontFamily` and others                      |
| Tabler Icons                          | `IconFont.Maui.TablerIcons`              | `TablerIconsRegular.FontFamily` and others                                      |
| UIFontIcons (Syncfusion)              | `SharedMauiXamlStylesLibrary.Syncfusion` | `UIFontIcons`                                                                   |

## Icons
Every icon font has its own class and its own styles. The end of the style key says which font it uses, so the icon and the style must match.

| Font          | Class                                | Label styles           | Button styles          |
| ------------- | ------------------------------------ | ---------------------- | ---------------------- |
| Pictogrammers | `MaterialDesignWebIcons`             | `*.MaterialDesign`     | `*.MaterialDesign`     |
| Google        | `MaterialDesignIconsOutlinedRegular` | `*.MaterialDesignIcon` | `*.MaterialDesignIcon` |
| Tabler        | `TablerIconsRegular`                 | `*.TablerIcon`         | `*.TablerIcons`        |

```xaml
xmlns:icons="clr-namespace:IconFont.Maui.MaterialDesignWebIcons;assembly=IconFont.Maui.MaterialDesignWebIcons"
xmlns:google="clr-namespace:IconFont.Maui.MaterialDesignIcons;assembly=IconFont.Maui.MaterialDesignIcons"
xmlns:tabler="clr-namespace:IconFont.Maui.TablerIcons;assembly=IconFont.Maui.TablerIcons"

<Label Style="{StaticResource Style.Core.Label.Icon.MaterialDesign}" Text="{x:Static icons:MaterialDesignWebIcons.Home}" />
<Label Style="{StaticResource Style.Core.Label.Icon.MaterialDesignIcon}" Text="{x:Static google:MaterialDesignIconsOutlinedRegular.Home}" />
<Label Style="{StaticResource Style.Core.Label.Icon.TablerIcon}" Text="{x:Static tabler:TablerIconsRegular.Home}" />
```

## Available control styles

# Core (.NET MAUI)
Ref: https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/

| Control                             | Available? |
| ----------------------------------- |:----------:|
| ActivityIndicator                   | ✅         |
| Border                              | ✅         |
| BoxView                             | ✅         |
| Button                              | ✅         |
| CheckBox                            | ✅         |
| CollectionView                      | ✅         |
| DatePicker                          | ✅         |
| Editor                              | ✅         |
| Entry                               | ✅         |
| Grid                                | ✅         |
| IndicatorView                       | ✅         |
| Label                               | ✅         |
| ListView                            | ✅         |
| Page                                | ✅         |
| Picker                              | ✅         |
| ProgressBar                         | ✅         |
| RadioButton                         | ✅         |
| RefreshView                         | ✅         |
| SearchBar                           | ✅         |
| SearchHandler                       | ✅         |
| Shadow                              | ✅         |
| Shell                               | ✅         |
| Slider                              | ✅         |
| StackLayout                         | ✅         |
| SwipeItem                           | ✅         |
| Switch                              | ✅         |
| TimePicker                          | ✅         |
| TitleBar                            | ✅         |
| AbsoluteLayout                      | ❌         |
| BindableLayout                      | ❌         |
| FlexLayout                          | ❌         |
| BlazorWebView                       | ❌         |
| CarouselView                        | ❌         |
| ContentView                         | ❌         |
| Ellipse                             | ❌         |
| Frame (obsolete)                    | ❌         |
| GraphicsView                        | ❌         |
| HybridWebView                       | ❌         |
| Image                               | ❌         |
| Line                                | ❌         |
| Map                                 | ❌         |
| Path                                | ❌         |
| Polygon                             | ❌         |
| Polyline                            | ❌         |
| Rectangle                           | ❌         |
| RoundRectangle                      | ❌         |
| ScrollView                          | ❌         |
| Stepper                             | ❌         |
| TableView                           | ❌         |
| TwoPaneView                         | ❌         |
| WebView                             | ❌         |

# Syncfusion
Ref: https://www.syncfusion.com/maui-controls

| Control               | Syncfusion | Syncfusion Toolkit |
| --------------------- |:----------:|:------------------:|
| SfAccordion           | ✅          | ✅                  |
| SfAutocomplete        | ✅          | ❌                  |
| SfAvatarView          | ✅          | ❌                  |
| SfBadgeView           | ✅          | ❌                  |
| SfBarcodeGenerator    | ✅          | ❌                  |
| SfBusyIndicator       | ✅          | ❌                  |
| SfButton              | ✅          | ✅                  |
| SfCalendar            | ✅          | ✅                  |
| SfCardView            | ❌          | ✅                  |
| SfCartesianChart      | ✅          | ❌                  |
| SfCheckBox            | ✅          | ❌                  |
| SfChip                | ✅          | ✅                  |
| SfCircularProgressBar | ✅          | ✅                  |
| SfComboBox            | ✅          | ❌                  |
| SfDateTimePicker      | ✅          | ✅                  |
| SfExpander            | ✅          | ✅                  |
| SfLinearProgressBar   | ✅          | ✅                  |
| SfListView            | ✅          | ❌                  |
| SfMaskedEntry         | ✅          | ❌                  |
| SfNumericEntry        | ✅          | ✅                  |
| SfPicker              | ✅          | ✅                  |
| SfRadialGauge         | ✅          | ❌                  |
| SfRating              | ✅          | ❌                  |
| SfScheduler           | ✅          | ❌                  |
| SfSegmentedControl    | ✅          | ✅                  |
| SfShimmer             | ✅          | ✅                  |
| SfSignaturePad        | ✅          | ❌                  |
| SfSlider              | ✅          | ❌                  |
| SfStepProgressBar     | ✅          | ❌                  |
| SfTabView             | ✅          | ✅                  |
| SfTextInputLayout     | ✅          | ✅                  |
| SfTreeMap             | ✅          | ❌                  |
| SfTreeView            | ✅          | ❌                  |

### RoadMap
https://www.syncfusion.com/products/roadmap/maui-controls

List to be continued...

## Usage
This library combines all styles in the `DefaultTheme.xaml`, which can be merged into your `LightTheme.xaml` / `DarkTheme.xaml`.

```xaml
<ResourceDictionary
    x:Class="KlipperRemoteControl.Themes.LightTheme"
    xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
    xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
    
    xmlns:shared="clr-namespace:AndreasReitberger.Shared;assembly=SharedMauiXamlStylesLibrary"
    >
    <ResourceDictionary.MergedDictionaries>
        <!-- Merge the DefaultTheme here -->
        <shared:DefaultTheme/>
    </ResourceDictionary.MergedDictionaries>

    <!-- Your style stuff -->
</ResourceDictionary>
```

Same applies to the DarkTheme.

The extension packages have a `DefaultTheme` too, in `AndreasReitberger.Shared.Syncfusion` and `AndreasReitberger.Shared.Syncfusion.Toolkit`.

# Style keys
The list of all styles is in [docs/style-keys.md](https://github.com/AndreasReitberger/SharedMauiXamlStyles/blob/main/docs/style-keys.md).

# Workarounds

1. There is a bug with the static `FontSizes` provided by MAUI. So the library uses numeric `FontSizes` till this is fixed
Ref: https://github.com/dotnet/maui/issues/21074

- Default: 11 (for reference)
- Body: 11
- Small: 9
- Micro: 7
- Medium: 13
 
# Licenses & Thirdparty
This project uses thirdparty fonts and libraries. All licenses are in the folder
[licenses](https://github.com/AndreasReitberger/SharedMauiXamlStyles/tree/main/licenses).
It's mandatory to also add those licenses to your final app. `LicenseManager.Libraries` returns a list of the fonts and their licenses.
