using System.Windows;

namespace CSGO_Smokes_App
{
    public partial class MainWindow : Window // fereastra principala
    {
        public MainWindow() 
        {
            InitializeComponent();
            //n e asiguram ca MainFrame navigheaza catre prima pagina
            MainFrame.Navigate(new Pages.MainMenuPage());
        }
    }
}