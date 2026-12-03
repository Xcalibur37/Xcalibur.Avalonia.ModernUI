using System;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Metadata;
using Avalonia.Styling;

[assembly: XmlnsDefinition("https://github.com/avaloniaui", "Xcalibur.Avalonia.ModernUI")]

namespace Xcalibur.Avalonia.ModernUI
{
    /// <summary>
    /// The Modern UI theme.  It loads FluentTheme with the Modern UI palettes, so no separate FluentTheme entry is needed.
    /// </summary>
    public class ModernUITheme : Styles
    {
        private static readonly Uri BaseUri = new("avares://Xcalibur.Avalonia.ModernUI/");

        /// <summary>
        /// Creates the theme.
        /// </summary>
        public ModernUITheme()
        {
            Add(new StyleInclude(BaseUri) { Source = new Uri(BaseUri, "ModernTheme.axaml") });
        }
    }
}
