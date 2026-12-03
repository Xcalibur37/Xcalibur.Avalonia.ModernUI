# Xcalibur.Avalonia.ModernUI.Demo

A desktop showcase for the [`Xcalibur.Avalonia.ModernUI`](../README.md) theme. Run it to see every themed control in Light and Dark, and read its source as a reference for adopting the theme in your own application.

<a href="https://github.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/blob/main/samples/sample-demo.png"><img src="https://github.com/Xcalibur37/Xcalibur.Avalonia.ModernUI/blob/main/samples/sample-demo.png" alt="Screenshot of the Xcalibur.Avalonia.ModernUI demo application (click for full size)" width="480"></a>

## Requirements

- .NET 11 SDK to build, because the demo targets both `net10.0` and `net11.0`. The built app runs on the .NET 10 or .NET 11 runtime.
- Windows is the primary target. The app is a standard Avalonia desktop app, but the theme asks for Segoe UI, which falls back to the platform default font elsewhere.

## Run it

From the solution root:

```powershell
dotnet run --project Xcalibur.Avalonia.ModernUI.Demo -f net11.0
```

Use `-f net10.0` to run the .NET 10 build.

Or open `Xcalibur.Avalonia.ModernUI.slnx` in Visual Studio and run the `Xcalibur.Avalonia.ModernUI.Demo` project.

## What you will see

The window has a top menu that switches between pages. There is no navigation framework: the menu just swaps the content of the main window.

| Menu | Page |
|------|------|
| **Home** | Introduction, the one-line setup snippet and a feature summary |
| **Controls** | A link list on the left that opens the control pages below |
| **Settings** | Switch between Light, Dark and Follow system |
| **About** | Credits to the original Modern UI for WPF, and its license |

Pages under **Controls**:

| Page | Shows |
|------|-------|
| Typography | Every text class, hyperlinks and separators |
| Buttons | Button, RepeatButton, ToggleButton, CheckBox (all states) and RadioButton |
| Input | TextBox (placeholder, disabled, password, multi-line), ComboBox, Slider, ProgressBar, CalendarDatePicker and DatePicker |
| Lists and trees | ListBox (single and multiple selection) and TreeView |
| Tabs | TabControl with Modern UI headers |
| Tables | TableView (the recommended control, with click-to-sort headers) and the deprecated DataGrid, side by side with the same data |
| Popups | ToolTip, ContextMenu (with a sub-menu) and Flyout |

## How the demo uses the theme

**1. One include in `App.axaml`.** No `FluentTheme` entry is needed, because the theme loads it:

```xml
<Application.Styles>
	<StyleInclude Source="avares://Xcalibur.Avalonia.ModernUI/ModernTheme.axaml" />
</Application.Styles>
```

**2. Extended client area in `MainWindow.axaml`.** The window draws its own title bar, and the content is pushed below it with the `WindowDecorationMargin` binding:

```xml
<Window ExtendClientAreaToDecorationsHint="True" ...>
	<DockPanel Margin="{Binding $parent[Window].WindowDecorationMargin}">
		<Menu DockPanel.Dock="Top" ...>
```

**3. Title bar icon.** `Assets/app.png` is an `AvaloniaResource`. It is set as `Window.Icon` (taskbar) and as the `ModernWindowIcon` resource in `App.axaml` (title bar):

```xml
<Application.Resources>
	<Bitmap x:Key="ModernWindowIcon">avares://Xcalibur.Avalonia.ModernUI.Demo/Assets/app.png</Bitmap>
</Application.Resources>
```

**4. Menu navigation in `MainWindow.axaml.cs`.** Each top-level `MenuItem` carries a `Tag` with the page name. On click, the page is created once, cached and shown. The active item gets the `current` class, which the theme draws in the selected colour:

```csharp
Host.Content = page;

foreach (var item in NavMenu.Items.OfType<MenuItem>())
	item.Classes.Set("current", (string?)item.Tag == key);
```

**5. Theme switching in `Views/SettingsView`.** Radio buttons set `RequestedThemeVariant`:

```csharp
Application.Current!.RequestedThemeVariant = ThemeVariant.Dark;
```

**6. Theme resources in your own XAML.** Pages use `DynamicResource` with the `Modern*` brushes and the typography classes, for example:

```xml
<TextBlock Classes="title" Text="Buttons" />
<Border Background="{DynamicResource ModernSurface}"
		BorderBrush="{DynamicResource ModernBorder}" />
```

## Project layout

```
Xcalibur.Avalonia.ModernUI.Demo/
├── App.axaml                  Theme include and title bar icon resource
├── Assets/app.png             Application icon
├── MainWindow.axaml(.cs)      Menu bar, content host and navigation
├── Program.cs
└── Views/
	├── HomeView.axaml
	├── ControlsView.axaml     Link list that hosts the control pages
	├── TypographyView.axaml
	├── ButtonsView.axaml
	├── InputView.axaml
	├── ListsView.axaml
	├── TabsView.axaml
	├── DataView.axaml         Tables page: TableView (with sorting) and DataGrid
	├── PopupsView.axaml
	├── SettingsView.axaml
	├── AboutView.axaml
	└── Views.cs               Code-behind for all of the views
```

## Adding your own page

1. Add a `UserControl` under `Views/` and a code-behind class for it in `Views/Views.cs`.
2. Add a `MenuItem` with a `Tag` to the menu in `MainWindow.axaml`, wired to `OnNavigate`.
3. Add the page to the `Create` switch in `MainWindow.axaml.cs`.

For another page under **Controls**, add a `ListBoxItem` with a `Tag` in `ControlsView.axaml` and a matching case in its `Create` switch.

## Sorting a TableView

`TableView` has no built-in column sorting, unlike the `DataGrid`. The **Tables** page adds it in `DataView` (in `Views/Views.cs`):

1. Handle `PointerReleased` on the table and find the clicked `TableViewColumnHeader` (ignoring the column resizer `Thumb`).
2. Work out the column from `header.Column` and cycle ascending, descending, then the original order.
3. Re-assign `ItemsSource` to the sorted list, and add a ▲ or ▼ to the column `Header` text.

## Packages

| Package | Version |
|---------|---------|
| Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent | 12.2.1 |
| Avalonia.Fonts.Inter | 12.2.1 |
| AvaloniaUI.DiagnosticsSupport (Debug only) | 2.2.3 |

`Avalonia.Controls.DataGrid` comes in through the theme library. `TableView` is part of core Avalonia (12.1 and later), so it needs no extra package.

## Credits and license

The theme is derived from [Modern UI for WPF (MUI)](https://github.com/kozw/mui) by First Floor Software, licensed under the [Microsoft Public License (Ms-PL)](https://github.com/firstfloorsoftware/mui/blob/master/LICENSE.md). See the theme library's README for details. The full license text is in [LICENSE](../LICENSE) and the attribution is in [NOTICE](../NOTICE).
