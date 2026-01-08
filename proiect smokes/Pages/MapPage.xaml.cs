using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CSGO_Smokes_App.Pages
{
    public partial class MapPage : Page
    {
        private string currentMap;

        public MapPage(string mapName)
        {
            InitializeComponent();
            this.currentMap = mapName;

            // actualizam titlul hartii in urmatoarea fereastra
            if (this.FindName("MapTitle") is TextBlock titleBox)
            {
                titleBox.Text = mapName.ToUpper();
            }
        }

        public void Side_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                string side = btn.Tag.ToString();
                NavigationService.Navigate(new SmokesPage(currentMap, side));
            }
        }

        public void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}