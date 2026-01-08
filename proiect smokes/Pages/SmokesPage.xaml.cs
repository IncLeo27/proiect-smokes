using System;

using System.Windows;

using System.Windows.Controls;

using System.Windows.Media;

using System.Windows.Navigation;



namespace CSGO_Smokes_App.Pages

{

    public partial class SmokesPage : Page // pagina cu smokes pentru o harta si o parte

    {

        private string currentMap; // harta curenta

        private string currentSide;// partea curenta (CT sau T)



        public SmokesPage(string map, string side) // constructorul paginii de smokes

        {

            InitializeComponent(); 

            this.currentMap = map;

            this.currentSide = side;

            GenerateSmokeButtons();

        }



        private void GenerateSmokeButtons() // genereaza butoanele pentru smokes in functie de harta si partea selectata

        {

            if (this.FindName("SmokesStackPanel") is StackPanel panel) // gasim panelul unde vom adauga butoanele

            {

                panel.Children.Clear(); 

                string m = currentMap?.ToLower().Replace(" ", "") ?? ""; 

                string s = currentSide?.ToUpper() ?? "";



                //am pregatit butoanele pentru fiecare harta si parte CT SAU T



                // 1. MIRAGE

                if (m == "mirage") // daca harta este mirage

                {

                    if (s == "CT") // daca partea este CT

                    {         //am adaugat butoane pentru smokes ct/t pentru fiecare harta/pozitie

                        AddBtn("SMOKE APS", "mirage ct/mirage_ct_aps_smoke4.mp4", panel); 

                        AddBtn("SMOKE MID", "mirage ct/mirage_ct_mid_smoke2.mp4", panel);

                        AddBtn("SMOKE PALAT", "mirage ct/mirage_ct_palat_smoke1.mp4", panel);

                        AddBtn("SMOKE RETAKE-B", "mirage ct/mirage_ct_retakeb_smoke3.mp4", panel);

                    }

                    else

                    {

                        AddBtn("SMOKE BENCH", "mirage t/mirage_t_bench_smoke1.mp4", panel);

                        AddBtn("SMOKE CONNECTOR", "mirage t/mirage_t_con_smoke1.mp4", panel);

                        AddBtn("SMOKE CT+TICKET", "mirage t/mirage_t_ct+tik_smoke1.mp4", panel);

                        AddBtn("SMOKE JUNGLE", "mirage t/mirage_t_jungla_smoke1.mp4", panel);

                        AddBtn("SMOKE WINDOW", "mirage t/mirage_t_windows_smoke1.mp4", panel);

                    }

                }

                // 2. INFERNO

                else if (m == "inferno")

                {

                    if (s == "CT")
                    {





                        AddBtn("SMOKE BANANA ", "inferno_ct/inferno_ct_banana_smoke1.mp4", panel);

                        AddBtn("SMOKE BANANA-CT ", "inferno_ct/inferno_ct_fullCover_banan_smoke1.mp4", panel);

                        AddBtn("SMOKE MID ", "inferno_ct/inferno_ct_mid_smoke1.mp4", panel);

                        AddBtn("SMOKE RAMPA ", "inferno_ct/inferno_ct_mid_smoke1.mp4", panel);

                        AddBtn("SMOKE CT-RETAKE-B ", "inferno_ct/inferno_ct_mid_smoke1.mp4", panel);

                    }





                    else
                    {
                        AddBtn("SMOKE B-CAR ", "inferno_t/inferno_t_car_b_smoke1.mp4", panel);
                        AddBtn("SMOKE A-CAR ", "inferno_t/inferno_t_carA_smoke1.mp4", panel);
                        AddBtn("SMOKE COFFINS ", "inferno_t/inferno_t_coffins_smoke1.mp4", panel);
                        AddBtn("SMOKE LIBRARY ", "inferno_t/inferno_t_librarie_moke1.mp4", panel);
                        AddBtn("SMOKE MID ", "inferno_t/inferno_t_mid_smoke1.mp4", panel);
                        AddBtn("SMOKE RUINS ", "inferno_t/inferno_t_ruine_smoke1.mp4", panel);
                    }

                }

                // 3. ANCIENT

                else if (m == "ancient")

                {

                    if (s == "CT")
                    {

                        AddBtn("SMOKE B-DOOR ", "ancient_ct/ancient_ct_bDoor_smoke1.mp4", panel);
                        AddBtn("SMOKE CAVE ", "ancient_ct/ancient_ct_cave_smoke1.mp4", panel);
                        AddBtn("SMOKE MID ", "ancient_ct/ancient_ct_mid_smoke1.mp4", panel);
                        AddBtn("SMOKE B-RAMP ", "ancient_ct/ancient_ct_rampaB_smoke1.mp4", panel);



                    }

                    else

                    {
                        AddBtn("SMOKE CT-DONUT ", "ancient_t/ancient_t_ct+donut_smoke1.mp4", panel);
                        AddBtn("SMOKE DONUT ", "ancient_t/ancient_t_donut_smoke1.mp4", panel);
                        AddBtn("SMOKE B ", "ancient_t/ancient_t_fulB_smoke1.mp4", panel);
                        AddBtn("SMOKE HEAVEN+RED  ", "ancient_t/ancient_t_heaven+red_smoke1.mp4", panel);
                        AddBtn("SMOKE SHORT-LONH ", "ancient_t/ancient_t_short+long_smoke1.mp4", panel);

                    }




                }

                // 4. DUST 2

                else if (m == "dust2")

                {

                    if (s == "CT")
                    {
                        AddBtn("SMOKE 1WAY-A ", "dust_ct/dust_ct_1wayA_smoke1.mp4", panel);
                        AddBtn("SMOKE B-LONG-DOORS ", "dust_ct/dust_ct_long-doors_smoke1.mp4", panel);
                        AddBtn("SMOKE A-MID", "dust_ct/dust_ct_mid_smoke1.mp4", panel);
                        AddBtn("SMOKE CT-LONG ", "dust_ct/dust_ct_portiLong_smoke1.mp4", panel);
                        AddBtn("SMOKE SHORT B-A ", "dust_ct/dust_ct_shortB-A_smoke1.mp4", panel);
                        AddBtn("SMOKE SHORT-TUNNEL ", "dust_ct/dust_ct_tunel_smoke1.mp4", panel);

                    }




                    if (s == "T")

                    {
                        AddBtn("SMOKE B-DOOR ", "dust_t/dust_t_Bdoor_smoke1.mp4", panel);
                        AddBtn("SMOKE LONG-CT ", "dust_t/dust_t_c_tAsmoke1.mp4", panel);
                        AddBtn("SMOKE SHORT-CT ", "dust_t/dust_t_ctS_smoke1.mp4", panel);
                        AddBtn("SMOKE T-SPAWN-LONG ", "dust_t/dust_t_long_smoke1.mp4", panel);
                        AddBtn("SMOKE MID ", "dust_t/dust_t_mid_smoke1.mp4", panel);
                        AddBtn("SMOKE T-SPAWN-XBOX ", "dust_t/dust_t_xBox_smoke1.mp4", panel);

                    }


                }
                // 5. TRAIN

                else if (m == "train")

                {
                    if (s == "CT")
                    {
                        AddBtn("SMOKE MAIN ", "train_ct/inferno_ct_main_smoke1.mp4", panel);
                        AddBtn("SMOKE STAIRS ", "train_ct/inferno_ct_stairs_smoke1.mp4", panel);
                    }




                    if (s == "T")

                    {
                        AddBtn("SMOKE B-CONNECTOR ", "train_t/inferno_t_b-con_smoke1.mp4", panel);
                        AddBtn("SMOKE B-EXECUTE ", "train_t/inferno_t_b-execute_smoke1.mp4", panel);
                        AddBtn("SMOKE CONNECTOR ", "train_t/inferno_t_con_smoke1.mp4", panel);
                        AddBtn("SMOKE RED ", "train_t/inferno_t_red_smoke1.mp4", panel);
                        AddBtn("SMOKE TUNNEL ", "train_t/inferno_t_tunel_smoke1.mp4", panel);
                        AddBtn("BONUS MOLLY  ", "train_t/inferno_t_bonus_molly.mp4", panel);

                    }
                }
                // 6. NUKE

                else if (m == "nuke")

                {

                    if (s == "CT")
                    {
                        AddBtn("SMOKE HUT", "nuke_ct/nuke_ct_hut_smoke1.mp4", panel);
                        AddBtn("SMOKE OUTSIDE", "nuke_ct/nuke_ct_outside_smoke1.mp4", panel);
                        AddBtn("SMOKE RAMP", "nuke_ct/nuke_ct_rampa_smoke1.mp4", panel);
                        AddBtn("SMOKE VENT+DOOR", "nuke_ct/nuke_ct_vent+usa_smoke1.mp4", panel);

                    }




                    if (s == "T")

                    {
                        AddBtn("SMOKE CROSS", "nuke_t/nuke_t_cross_smoke1.mp4", panel);
                        AddBtn("SMOKE MAIN", "nuke_t/nuke_t_main_smoke1.mp4", panel);
                        AddBtn("SMOKE RAMP", "nuke_t/nuke_t_rampa_smoke1.mp4", panel);
                        AddBtn("SMOKE SECRET+GARAGE", "nuke_t/nuke_t_secret-garaj_smoke1.mp4", panel);
                        AddBtn("SMOKE A-SITE", "nuke_t/nuke_t_siteA_smoke1.mp4", panel);
                        AddBtn("SMOKE A-SITE2", "nuke_t/nuke_t_siteA2_smoke1.mp4", panel);
                    }

                }

                // 7. OVERPASS

                else if (m == "overpass")

                {

                    if (s == "CT")
                    {
                        AddBtn("SMOKE B", "overp_ct/overp_ct_b_smoke1.mp4", panel);
                        AddBtn("SMOKE CANAL+SHORT ", "overp_ct/overp_ct_canal+short_smoke1.mp4", panel);
                        AddBtn("SMOKE MID", "overp_ct/overp_ct_mid_smoke1.mp4", panel);
                        AddBtn("SMOKE T-RAMP", "overp_ct/overp_ct_t-ramp_smoke1.mp4", panel);


                    }




                    if (s == "T")

                    {
                        AddBtn("SMOKE BAIE-X2", "overp_t/overp_t_baieX2_smoke1.mp4", panel);
                        AddBtn("SMOKE B SITE", "overp_t/overp_t_Bsite_smoke1.mp4", panel);
                        AddBtn("SMOKE HEAVEN", "overp_t/overp_t_heaven_smoke1.mp4", panel);
                        AddBtn("SMOKE SITE A", "overp_t/overp_t_siteA_smoke1.mp4", panel);
                        AddBtn("SMOKE SITE B", "overp_t/overp_t_siteB_smoke1.mp4", panel);

                    }

                }

            }

        }



        private void AddBtn(string title, string path, StackPanel p) 

        {

            Button b = new Button 

            {

                Content = title,

                Tag = path,

                Width = 350,

                Height = 60,

                Margin = new Thickness(5),

                FontSize = 20,

                FontWeight = FontWeights.Bold,

                Background = new SolidColorBrush(Color.FromRgb(45, 45, 45)),

                Foreground = Brushes.White,

                Cursor = System.Windows.Input.Cursors.Hand

            };

            b.Click += (s, e) => NavigationService.Navigate(new VideoPage(b.Tag.ToString()));

            p.Children.Add(b);

        }



        private void Back_Click(object sender, RoutedEventArgs e)

        {

            NavigationService.GoBack();

        }

    }

}