using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Xcalibur.Avalonia.ModernUI.Demo.Views;

namespace Xcalibur.Avalonia.ModernUI.Demo
{
	public partial class MainWindow : Window
	{
		private readonly Dictionary<string, Control> _pages = new();

		public MainWindow()
		{
			InitializeComponent();
			Navigate("Home");
		}

		private void OnNavigate(object? sender, RoutedEventArgs e)
		{
			if (sender is MenuItem { Tag: string key })
			{
				Navigate(key);
			}
		}

		private void Navigate(string key)
		{
			if (!_pages.TryGetValue(key, out var page))
			{
				_pages[key] = page = Create(key);
			}

			Host.Content = page;

			foreach (var item in NavMenu.Items.OfType<MenuItem>())
			{
				item.Classes.Set("current", (string?)item.Tag == key);
			}
		}

		private static Control Create(string key) => key switch
		{
			"Home" => new HomeView(),
			"Controls" => new ControlsView(),
			"Settings" => new SettingsView(),
			"About" => new AboutView(),
			_ => new TextBlock { Text = key },
		};
	}
}
