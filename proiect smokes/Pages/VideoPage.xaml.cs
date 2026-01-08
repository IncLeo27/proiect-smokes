using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace CSGO_Smokes_App.Pages
{
    public partial class VideoPage : Page
    {
        public VideoPage(string videoPath)
        {
            InitializeComponent();

            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory; // obtinem directorul de baza al aplicatiei
                string relativePath = videoPath.StartsWith("Videos") ? videoPath : Path.Combine("Videos", videoPath);// construim calea relativa
                string fullPath = Path.GetFullPath(Path.Combine(baseDir, relativePath));// construim calea completa catre fisierul video

                if (File.Exists(fullPath)) // verificam daca fisierul exista
                {
                    MyVideoPlayer.Source = new Uri(fullPath, UriKind.Absolute); // setam sursa video-ului
                    MyVideoPlayer.Play(); // pornim redarea video-ului
                }
                else
                {
                    MessageBox.Show("Fișierul NU există la adresa:\n" + fullPath); // afisam un mesaj de eroare daca fisierul nu exista
                }
            }
            catch (Exception ex) // prindem orice exceptie care poate aparea
            {
                MessageBox.Show("Eroare la încărcarea video-ului: " + ex.Message); // afisam un mesaj de eroare in caz de exceptie
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (MyVideoPlayer != null)
            {
                MyVideoPlayer.Stop();
                MyVideoPlayer.Source = null;
            }
            NavigationService.GoBack();
        }
    }
} 