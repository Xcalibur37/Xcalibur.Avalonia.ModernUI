using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace Xcalibur.Avalonia.ModernUI.Demo.Views
{
    public partial class HomeView : UserControl
    {
        public HomeView() => InitializeComponent();
    }

    public partial class TypographyView : UserControl
    {
        public TypographyView() => InitializeComponent();
    }

    public partial class ButtonsView : UserControl
    {
        public ButtonsView() => InitializeComponent();
    }

    public partial class InputView : UserControl
    {
        public InputView() => InitializeComponent();
    }

    public partial class ListsView : UserControl
    {
        public ListsView() => InitializeComponent();
    }

    public partial class TabsView : UserControl
    {
        public TabsView() => InitializeComponent();
    }

    public partial class PopupsView : UserControl
    {
        public PopupsView() => InitializeComponent();
    }

    public partial class AboutView : UserControl
    {
        public AboutView() => InitializeComponent();
    }

    public partial class DataView : UserControl
    {
        private static readonly (string Header, Func<Planet, IComparable> Key)[] Columns =
        {
            ("Name", p => p.Name),
            ("DistanceAu", p => p.DistanceAu),
            ("DiameterKm", p => p.DiameterKm),
        };

        private readonly List<Planet> _planets;
        private int _sortColumn = -1;
        private bool _descending;

        public DataView()
        {
            InitializeComponent();
            _planets = new List<Planet>
            {
                new("Mercury", 0.39, 4879),
                new("Venus", 0.72, 12104),
                new("Earth", 1.00, 12756),
                new("Mars", 1.52, 6792),
                new("Jupiter", 5.20, 142984),
                new("Saturn", 9.58, 120536),
                new("Uranus", 19.22, 51118),
                new("Neptune", 30.05, 49528),
            };
            Grid.ItemsSource = _planets;
            Table.ItemsSource = _planets;
            Table.AddHandler(PointerReleasedEvent, OnTableHeaderClick, RoutingStrategies.Bubble);
        }

        // TableView has no built-in sorting, so sort the bound list when a header is clicked.
        private void OnTableHeaderClick(object? sender, PointerReleasedEventArgs e)
        {
            if (e.InitialPressMouseButton != MouseButton.Left || e.Source is not Visual source)
                return;

            // Ignore the column resizer.
            if (source.FindAncestorOfType<Thumb>(true) is not null)
                return;

            var header = source.FindAncestorOfType<TableViewColumnHeader>(true);
            var index = header?.Column is { } column ? Table.Columns.IndexOf(column) : -1;
            if (index < 0)
                return;

            if (index != _sortColumn)
            {
                _sortColumn = index;
                _descending = false;
            }
            else if (!_descending)
            {
                _descending = true;
            }
            else
            {
                _sortColumn = -1;
            }

            var key = _sortColumn >= 0 ? Columns[_sortColumn].Key : null;
            Table.ItemsSource = key is null ? _planets
                : (_descending ? _planets.OrderByDescending(key) : _planets.OrderBy(key)).ToList();

            for (var i = 0; i < Columns.Length; i++)
            {
                var glyph = i != _sortColumn ? string.Empty : _descending ? " ▼" : " ▲";
                Table.Columns[i].Header = Columns[i].Header + glyph;
            }
        }

        public record Planet(string Name, double DistanceAu, int DiameterKm);
    }

    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            InitializeComponent();

            var current = Application.Current!.RequestedThemeVariant;
            if (current == ThemeVariant.Light)
                LightOption.IsChecked = true;
            else if (current == ThemeVariant.Dark)
                DarkOption.IsChecked = true;
            else
                SystemOption.IsChecked = true;
        }

        private void OnThemeChanged(object? sender, RoutedEventArgs e)
        {
            if (sender is not RadioButton { IsChecked: true } option)
                return;

            Application.Current!.RequestedThemeVariant =
                option == LightOption ? ThemeVariant.Light :
                option == DarkOption ? ThemeVariant.Dark :
                ThemeVariant.Default;
        }
    }

    public partial class ControlsView : UserControl
    {
        private readonly Dictionary<string, Control> _pages = new();

        public ControlsView()
        {
            InitializeComponent();
            Links.SelectedIndex = 0;
        }

        private void OnLinkChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (Links.SelectedItem is not ListBoxItem { Tag: string key })
                return;

            if (!_pages.TryGetValue(key, out var page))
                _pages[key] = page = Create(key);

            PageHost.Content = page;
        }

        private static Control Create(string key) => key switch
        {
            "Typography" => new TypographyView(),
            "Buttons" => new ButtonsView(),
            "Input" => new InputView(),
            "Lists" => new ListsView(),
            "Tabs" => new TabsView(),
            "Data" => new DataView(),
            "Popups" => new PopupsView(),
            _ => new TextBlock { Text = key },
        };
    }
}
