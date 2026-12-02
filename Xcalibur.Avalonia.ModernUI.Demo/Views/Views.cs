using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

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
        public DataView()
        {
            InitializeComponent();
            Grid.ItemsSource = new List<Planet>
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
