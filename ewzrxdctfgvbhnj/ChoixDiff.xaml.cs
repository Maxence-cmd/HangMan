using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Pendu
{
    public partial class ChoixDiff : Window
    {
        public string DifficulteChoisie { get; private set; }

        public ChoixDiff()
        {
            InitializeComponent();

        }

        private void BtnFacile_Click(object sender, RoutedEventArgs e)
        {
            DifficulteChoisie = "Facile";
            this.DialogResult = true;
            this.Close();
        }

        private void BtnMoyen_Click(object sender, RoutedEventArgs e)
        {
            DifficulteChoisie = "Moyen";
            this.DialogResult = true;
            this.Close();
        }

        private void BtnDifficile_Click(object sender, RoutedEventArgs e)
        {
            DifficulteChoisie = "Difficile";
            this.DialogResult = true;
            this.Close();
        }
        private void BtnFacile_MouseEnter(object sender, MouseEventArgs e)
        {
            ChangerFond("fleur.png");
        }

        private void BtnMoyen_MouseEnter(object sender, MouseEventArgs e)
        {
            ChangerFond("foret.png");
        }

        private void BtnDifficile_MouseEnter(object sender, MouseEventArgs e)
        {
            ChangerFond("feu.png");
        }

        private void Btn_MouseLeave(object sender, MouseEventArgs e)
        {
            // Revenir à l’image par défaut quand la souris quitte un bouton
            ChangerFond("fond_default.jpg");
        }

        private void ChangerFond(string nomImage)
        {
            try
            {
                string uri = $"pack://application:,,,/Image/{nomImage}";
                fondImage.Source = new BitmapImage(new Uri(uri));
            }
            catch
            {
                // Si une image est manquante, on ignore pour éviter un crash
            }
        }
    }
}
