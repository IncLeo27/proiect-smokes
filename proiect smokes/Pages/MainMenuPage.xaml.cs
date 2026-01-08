using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CSGO_Smokes_App.Pages
{
    public partial class MainMenuPage : Page // pagina principala cu harti
    {
        public MainMenuPage() 
        {
            InitializeComponent();
        }

        private void Map_Click(object sender, RoutedEventArgs e) // cand apasam pe o harta
        {
            if (sender is Button btn && btn.Tag != null) // verificam butonul apasat
            {
                string mapName = btn.Tag.ToString();// preluam numele hartii din Tag
                // navigam carte mapPage si trimitem numele hartii
                NavigationService.Navigate(new MapPage(mapName)); // navigam catre pagina hartii
            }
        }
    }
}