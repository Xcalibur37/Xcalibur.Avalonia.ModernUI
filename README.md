# Xcalibur.Avalonia.ModernUI

A theme library that brings the look of [Modern UI for WPF (MUI)](https://github.com/kozw/mui) to [Avalonia](https://avaloniaui.net/).

[![Xcalibur.Avalonia.ModernUI applied to the demo application (click for full size)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo.png)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo.png)

[![Xcalibur.Avalonia.ModernUI demo application, screenshot 2 (click for full size)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-2.png)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-2.png)

[![Xcalibur.Avalonia.ModernUI demo application, screenshot 3 (click for full size)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-3.png)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-3.png)

[![Xcalibur.Avalonia.ModernUI demo application, screenshot 4 (click for full size)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-4.png)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-4.png)

[![Xcalibur.Avalonia.ModernUI demo application, screenshot 5 (click for full size)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-5.png)](https://raw.githubusercontent.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/main/samples/sample-demo-5.png)

Only the **styling** is ported: flat, square controls, a fixed `#1ba1e2` accent, Segoe UI typography and Light/Dark variants. There are no custom controls, no BBCode, no converters and no navigation framework. Everything is a standard Avalonia control that has been restyled.

The theme sits on top of `FluentTheme`. It overrides Fluent's palette and resource keys, and replaces Fluent's templates with custom `ControlTheme`s only where the look differs.

See the [`Xcalibur.Avalonia.ModernUI.Demo`](Xcalibur.Avalonia.ModernUI.Demo/README.md) project for a running showcase of every themed control.

## Contents

- [Requirements](#requirements)
- [Getting started](#getting-started)
- [Window chrome](#window-chrome)
- [What is themed](#what-is-themed)
- [Typography classes](#typography-classes)
- [Menu](#menu)
- [Theme variants](#theme-variants)
- [Resource keys](#resource-keys)
- [Project layout](#project-layout)
- [Customization](#customization)
- [Known limitations](#known-limitations)
- [Credits and license](#credits-and-license)

## Requirements

| Dependency | Version |
|------------|---------|
| .NET | 10.0 and 11.0 |
| Avalonia | 12.2.1 |
| Avalonia.Themes.Fluent | 12.2.1 |
| Avalonia.Controls.DataGrid | 12.1.2 |

`Avalonia.Controls.DataGrid` is brought in transitively so DataGrid is themed out of the box. See [Known limitations](#known-limitations).

## Getting started

1. Reference the library from your Avalonia application:

   ```xml
   <ProjectReference Include="..\Xcalibur.Avalonia.ModernUI\Xcalibur.Avalonia.ModernUI.csproj" />
   ```

2. Replace `FluentTheme` in `App.axaml` with `<ModernUITheme />`. The theme already loads `FluentTheme` itself, so do not add it a second time.

   ```xml
   <Application xmlns="https://github.com/avaloniaui"
				xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
				x:Class="MyApp.App"
				RequestedThemeVariant="Default">

	   <Application.Styles>
		   <ModernUITheme />
	   </Application.Styles>
   </Application>
   ```

   `ModernUITheme` is in the default Avalonia XML namespace, so it needs no prefix. If you prefer an explicit include, this is equivalent:

   ```xml
   <StyleInclude Source="avares://Xcalibur.Avalonia.ModernUI/ModernTheme.axaml" />
   ```

3. Run the app. Light or Dark is picked from `RequestedThemeVariant` (`Default` follows the system).

## Window chrome

The theme restyles Avalonia's drawn window decorations (`WindowDrawnDecorations`) with:

- a 1px accent frame drawn by the `Window` template: 50% accent while the window is inactive, full accent while active, and none when maximized or full screen. On Windows it sits 1px below the top edge, because Windows paints its own line over the top row, and has an 8px corner radius to follow the rounded corners of Windows 11. Override the `ModernWindowCornerRadius` resource (for example to `0` on Windows 10) and `ModernWindowFrameMargin` to change this,
- a faint accent header gradient across the top 96px (Light only), also drawn by the `Window` template,
- flat caption buttons (minimize, maximize/restore, full screen, close) coloured with the link-button colours, with a grey hover background, an accent pressed background and a red pressed state for close,
- a small bold window title, with an optional application icon to its left (16x16, 8px gap).

To use it, extend the client area into the title bar and push your content below it:

```xml
<Window xmlns="https://github.com/avaloniaui"
		xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
		x:Class="MyApp.MainWindow"
		ExtendClientAreaToDecorationsHint="True"
		Title="My application">

	<DockPanel Margin="{Binding $parent[Window].WindowDecorationMargin}">
		<!-- your content -->
	</DockPanel>
</Window>
```

The `WindowDecorationMargin` binding is required. Without it your content is drawn under the title bar and covers it, which also stops the window from being dragged.

### Title bar icon

Avalonia's drawn decorations do not draw an icon, and `Window.Icon` (a platform `WindowIcon`) is not an `IImage`, so the theme cannot read it. Instead, the title bar shows the image stored in the `ModernWindowIcon` resource. Define it in `Application.Resources`:

```xml
<Application.Resources>
	<Bitmap x:Key="ModernWindowIcon">avares://MyApp/Assets/app.png</Bitmap>
</Application.Resources>
```

Set `Window.Icon` as well so the taskbar and Alt+Tab show the same icon. When the resource is not defined, no icon is shown and the title keeps its normal position.

## What is themed

### Custom control themes

These controls have their own `ControlTheme`, because the Fluent template differs visually from Modern UI.

| Control | Notes |
|---------|-------|
| `CheckBox` | Square 16px box with a filled mark when checked, indeterminate state, accent fill while pressed |
| `RadioButton` | Square 16px box with a small filled square when checked, accent fill while pressed |
| `ListBox` / `ListBoxItem` | Transparent, no border. Hover uses a grey fill. The selected item uses the accent fill with bold text |
| `ScrollBar` | Classic always-visible bar with a bordered thumb and arrow line buttons |
| `TabControl` / `TabItem` | Bold 15px text headers with no chrome. Muted, then hover, then selected colours |
| `Menu` / top-level `MenuItem` | 40px tall bar, Segoe UI Light 23px headers, popups with a 1px accent border |
| `Separator` | 1px line with `8,4` margin |
| `GridSplitter` | Flat, separator-coloured |
| `WindowDrawnDecorations` | See [Window chrome](#window-chrome) |

### Resource overrides on Fluent templates

These controls keep Fluent's template. The Fluent template already matches Modern UI once colours, corner radii and padding are overridden, so no custom theme is needed.

| Control | What is overridden |
|---------|--------------------|
| `Button`, `RepeatButton`, `ToggleButton` | Flat square look, grey hover, accent pressed and checked states |
| `HyperlinkButton` | Link-button colours for normal, hover and pressed |
| `TextBox` | Square border, hover and focus borders, padding and minimum size |
| `ComboBox` / `ComboBoxItem` | Colours, padding and popup |
| `Slider` | Thumb and track colours |
| `ProgressBar` | Accent bar on a grey track |
| `ToolTip` | 1px accent border |
| `Flyout`, `MenuFlyout`, `ContextMenu`, `MenuItem` | Popup background and border, accent hover with selected text colour |
| `TreeView` / `TreeViewItem` | Selection and hover colours |
| `Calendar`, `CalendarDatePicker`, `DatePicker` | Colours |
| `DataGrid` | Header, row, cell, grid line and selection colours |
| `TableView` | Header, row and cell colours, 32px rows and horizontal grid lines, matching the DataGrid look |

### Global defaults

- `Window` background and foreground use the Modern UI colours.
- Corner radius is `0` everywhere.
- `ScrollViewer.AllowAutoHide` is `False`, so scroll bars are always visible.
- The default font family is `Segoe UI`, falling back to the platform default. The default font size is 13.
- `HyperlinkButton` shows a hand cursor.

## Typography classes

Apply these to a `TextBlock` with `Classes`:

| Class | Style |
|-------|-------|
| `heading1` | 30px |
| `heading2` | 16px bold |
| `heading3` | 13px bold |
| `title` | Segoe UI Light, 23px |
| `small` | 11px |
| `emphasis` | 11px bold |
| `fixed` | Consolas (falls back to Cascadia Mono, Menlo, then monospace) |
| `modernWindowTitle` | 9px bold |

```xml
<TextBlock Classes="title" Text="Settings" />
<TextBlock Classes="heading2" Text="Appearance" />
<TextBlock Classes="small" Text="Muted helper text" Foreground="{DynamicResource ModernTextMuted}" />
```

## Menu

Top-level menu items are drawn as large light-weight text headers. They are not tabs, so the theme can't know which page is current. To mark the active item, add the `current` class to the top-level `MenuItem`; it is drawn in the selected colour:

```xml
<Menu>
	<MenuItem Header="Home" Classes="current" />
	<MenuItem Header="Controls" />
</Menu>
```

Set and clear the class from code when you navigate:

```csharp
item.Classes.Set("current", isCurrent);
```

## Theme variants

Each variant has its own resource dictionary, so every colour switches automatically with `RequestedThemeVariant`:

```csharp
Application.Current!.RequestedThemeVariant = ThemeVariant.Dark; // or Light / Default
```

| | Light | Dark |
|--|-------|------|
| Window background | `#ffffff` | `#252526` |
| Text | `#333333` | `#d1d1d1` |
| Accent | `#1ba1e2` | `#1ba1e2` |
| Header gradient | Accent fading to transparent, 10% opacity | None |

## Resource keys

All Modern UI colours are exposed as brushes. Use them with `DynamicResource` so they follow the active theme variant:

```xml
<Border Background="{DynamicResource ModernSurface}"
		BorderBrush="{DynamicResource ModernBorder}"
		BorderThickness="1" />
```

| Group | Keys |
|-------|------|
| Accent | `ModernAccentBrush` |
| Surfaces | `ModernWindowBackground`, `ModernSurface`, `ModernHover`, `ModernPopupBackground`, `ModernInputBackgroundHover` |
| Borders | `ModernBorder`, `ModernBorderHover`, `ModernSeparator` |
| Text | `ModernWindowText`, `ModernText`, `ModernTextSelected`, `ModernTextMuted`, `ModernButtonTextDisabled` |
| Window | `ModernWindowBorder`, `ModernWindowBorderActive`, `ModernWindowHeaderGradient` |
| Menu | `ModernMenuText`, `ModernMenuTextHover`, `ModernMenuTextSelected` |
| Links | `ModernLinkButtonText`, `ModernLinkButtonTextHover`, `ModernLinkButtonTextPressed` |
| Caption buttons | `ModernCaptionButtonBackgroundHover`, `ModernCaptionButtonForegroundHover`, `ModernCaptionButtonForegroundPressed`, `ModernCloseButtonBackgroundPressed`, `ModernCloseButtonForegroundPressed` |
| Scroll bar | `ModernScrollBarBackground`, `ModernScrollBarThumbBackground`, `ModernScrollBarThumbBackgroundHover`, `ModernScrollBarThumbBackgroundDragging`, `ModernScrollBarThumbBorder`, `ModernScrollBarThumbForeground`, `ModernScrollBarThumbForegroundHover`, `ModernScrollBarThumbForegroundDragging` |
| Slider | `ModernSliderThumb`, `ModernSliderThumbHover`, `ModernSliderThumbDisabled` |
| TableView | Themed through the Fluent `TableViewRow*` and `TableViewColumnHeaderSeparatorBackground` keys, which are mapped to the Modern brushes above |

Non-themed (shared) resources, defined in `Resources/Shared.axaml`:

| Key | Value |
|-----|-------|
| `ContentControlThemeFontFamily` | `Segoe UI, $Default` |
| `ModernLightFontFamily` | `Segoe UI Light, Segoe UI, $Default` |
| `ModernFixedFontFamily` | `Consolas, Cascadia Mono, Menlo, monospace` |
| `ControlContentThemeFontSize` | 13 |
| `ModernSmallFontSize` | 11 |
| `ModernFixedFontSize` | 13.333 |
| `TabItemHeaderFontSize` | 15 |
| `MenuBarHeight` | 40 |
| `TabItemMinHeight` | 32 |
| `ScrollBarSize` | 17 |
| `ControlCornerRadius`, `OverlayCornerRadius` | 0 |

## Project layout

```
Xcalibur.Avalonia.ModernUI/
├── ModernUITheme.cs             The <ModernUITheme /> element (loads ModernTheme.axaml)
├── ModernTheme.axaml            Root theme: FluentTheme + palettes, DataGrid, and all includes below
├── Resources/
│   ├── Shared.axaml             Fonts, sizes and metrics (not theme specific)
│   ├── Light.axaml              Light brushes and Fluent key overrides
│   └── Dark.axaml               Dark brushes and Fluent key overrides
├── Controls/                    Custom control themes
│   ├── CheckRadio.axaml
│   ├── ListBox.axaml
│   ├── ScrollBar.axaml
│   ├── TabControl.axaml
│   ├── TableView.axaml          TableView and its header strip, styled like the DataGrid
│   ├── Menu.axaml               Menu, top-level MenuItem, Separator, GridSplitter
│   ├── Window.axaml             Window template: header gradient and accent frame
│   └── WindowDecorations.axaml  Title bar, icon, caption buttons and drop shadow
└── Styles/
	└── ModernStyles.axaml       Window defaults, scroll viewer, typography classes, TableView row lines
```

How it fits together, in the order `ModernTheme.axaml` loads it:

1. `FluentTheme`, with a Light and a Dark `ColorPaletteResources` that carry the accent and grey ramp.
2. The DataGrid Fluent theme.
3. `Styles/ModernStyles.axaml`.
4. Resource dictionaries: `Shared`, `Light`, `Dark`, then the `Controls/*` themes.

Later resources win, so the Modern UI keys override Fluent's.

## Customization

The accent colour and palette are fixed by design, to match Modern UI. To change them, edit:

- `ModernTheme.axaml`, for the Fluent palettes (`Accent`, `RegionColor`, and so on),
- `Resources/Light.axaml` and `Resources/Dark.axaml`, for the `Modern*` brushes.

The accent appears in both of those places, because a `StaticResource` in one dictionary file can't see another file's resources. Update both.

To restyle one control without forking the library, give it its own `Theme` or add a `Style` in your application. Your application's styles load after the library's.

## Known limitations

- **Text casing.** Modern UI for WPF shows top-level menu items in lowercase and sub-menu items in uppercase. Avalonia has no equivalent text transform, so this is not reproduced. Write headers in the case you want.
- **Fixed accent.** There is no runtime accent picker.
- **Segoe UI.** It is a Windows font. On other platforms the theme falls back to the default font family.
- **Scroll bars.** The overlay/auto-hide behaviour is disabled for `ScrollViewer`, so bars are always visible, as in Modern UI.
- **DataGrid is deprecated.** `Avalonia.Controls.DataGrid` is marked deprecated by the Avalonia team and receives only bug fixes. It is still styled here, but may be made optional in future. `TableView` (part of core Avalonia from 12.1) is the recommended replacement for read-only data and is styled to look the same. It has no built-in column sorting; the demo shows how to add it.
- **Not ported.** Modern UI for WPF's own controls (`ModernWindow`, `ModernFrame`, `ModernTab`, `ModernButton`, `ModernDialog`, `BBCodeBlock`, `ModernProgressRing` and so on), its navigation framework and its runtime appearance manager.

## Credits and license

This work is derived from the styling of [Modern UI for WPF (MUI)](https://github.com/kozw/mui) by First Floor Software, a spin-off of [XAML Spy](http://xamlspy.com). Modern UI for WPF is Copyright © First Floor Software and licensed under the [Microsoft Public License (Ms-PL)](https://github.com/firstfloorsoftware/mui/blob/master/LICENSE.md).

Because this library is a derivative of that work, the Ms-PL applies to it. The full text is in [LICENSE](LICENSE) and the attribution is in [NOTICE](NOTICE). If you redistribute any of the source, include a copy of the Ms-PL and keep the original copyright and attribution notices.

Built on [Avalonia](https://avaloniaui.net/) and its Fluent theme.
