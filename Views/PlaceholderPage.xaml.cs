using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace E3_Barroc_Intens.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PlaceholderPage : Page
    {
        public PlaceholderPage()
        {
            InitializeComponent();
        }

        // De menutekst komt als parameter mee en wordt de titel
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            TitleText.Text = e.Parameter as string ?? string.Empty;
            Loaded += PlaceholderPage_Loaded;
        }

        // SG - Pas na het laden kijken: MainWindow wist de geschiedenis direct na een menuklik
        private void PlaceholderPage_Loaded(object sender, RoutedEventArgs e)
        {
            Loaded -= PlaceholderPage_Loaded;
            TerugKnop.Visibility = Frame.CanGoBack ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TerugKnop_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
