# Migration

## 1.3.8

### Icon styles for labels

In 1.3.5 to 1.3.7 the label and span styles `*.MaterialDesign` used the font of `IconFont.Maui.MaterialDesignIcons` (Google).
They now use the web font (Pictogrammers) again, like before 1.3.5 and like the button styles `*.MaterialDesign`.
If a label shows icons of `IconFont.Maui.MaterialDesignIcons`, use the style that ends with `.MaterialDesignIcon`:

```xaml
<!-- Google -->
<Label Style="{StaticResource Style.Core.Label.Icon.MaterialDesignIcon}" Text="{x:Static google:MaterialDesignIconsOutlinedRegular.Home}" />
<!-- Pictogrammers -->
<Label Style="{StaticResource Style.Core.Label.Icon.MaterialDesign}" Text="{x:Static icons:MaterialDesignWebIcons.Home}" />
```

### Removed font keys

The resources `FontAwesome5Brands`, `FontAwesome5Regular` and `FontAwesome5Solid` are gone. The fonts themselves are not part of
the package since 1.3.5. If your app ships Font Awesome, use the alias you registered: `FontFamily="FontAwesome5Solid"`.

### Editor

The styles for `Editor` and `BorderlessEditor` set `AutoSize="TextChanges"`, so the control grows with its text.
For a fixed size set `HeightRequest` or `AutoSize="Disabled"`.

### .NET 11

The packages support .NET 10 and .NET 11. With .NET 11 the minimum Android version is 7.0 (API level 24).

## 1.3.5

The icon classes and fonts moved to their own packages, which are installed with `SharedMauiXamlStylesLibrary`.
The namespace `AndreasReitberger.Shared.FontIcons` no longer exists.

| Before                                    | Now                                                                              |
| ----------------------------------------- | -------------------------------------------------------------------------------- |
| `MaterialIcons`                           | `MaterialDesignWebIcons` from `IconFont.Maui.MaterialDesignWebIcons`             |
| `FluentIcons`, `FluentFontIcons.ttf`      | removed without a replacement in this library                                    |
| Font Awesome 5 fonts                      | removed without a replacement in this library                                    |
| `SyncfusionIcons` (`.Syncfusion` package) | still in `AndreasReitberger.Shared.Syncfusion.FontIcons`, but marked as obsolete |

1. Replace the namespace.

   ```xaml
   <!-- Before -->
   xmlns:icons="clr-namespace:AndreasReitberger.Shared.FontIcons;assembly=SharedMauiXamlStylesLibrary"
   <!-- Now -->
   xmlns:icons="clr-namespace:IconFont.Maui.MaterialDesignWebIcons;assembly=IconFont.Maui.MaterialDesignWebIcons"
   ```

   In C# replace `using AndreasReitberger.Shared.FontIcons;` with `using IconFont.Maui.MaterialDesignWebIcons;`.

2. Replace the class: `{x:Static icons:MaterialIcons.Home}` becomes `{x:Static icons:MaterialDesignWebIcons.Home}`.

3. Most icon names stay the same. In these a letter after a digit is now upper case:

   | Before                    | Now                       |
   | ------------------------- | ------------------------- |
   | `Printer3d*`              | `Printer3D*`              |
   | `Rotate3d*`               | `Rotate3D*`               |
   | `Video2d`, `Video3d*`     | `Video2D`, `Video3D*`     |
   | `Video4kBox`              | `Video4KBox`              |
   | `Signal2g` to `Signal5g`  | `Signal2G` to `Signal5G`  |

   Three names now show a different icon. The former one has a new name:

   | Name                | Former icon                |
   | ------------------- | -------------------------- |
   | `CloudCheck`        | `CloudCheckVariant`        |
   | `CloudCheckOutline` | `CloudCheckVariantOutline` |
   | `CloudRefresh`      | `CloudRefreshVariant`      |

4. `InitializeSharedMauiStyles()` registers the icon fonts. You don't have to copy them into your app or add them with `AddFont`.

## 1.1.0

The Syncfusion styles moved to the packages `SharedMauiXamlStylesLibrary.Syncfusion` and
`SharedMauiXamlStylesLibrary.Syncfusion.Toolkit`.

## 1.0.9

The icons are no longer resources, because they slowed down the start of the app. Replace
`{StaticResource MaterialDesign_{IconName}}` with `{x:Static icons:MaterialDesignWebIcons.{IconName}}` and add the namespace from above.
