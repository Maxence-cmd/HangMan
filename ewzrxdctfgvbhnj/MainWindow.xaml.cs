using System;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pendu

{

    /// <summary>

    /// Interaction logic for MainWindow.xaml

    /// </summary>

    public partial class MainWindow : Window

    {
        private int erreurs = 1;
        private int maxErreurs = 6;
        private string motADeviner;
        private string motCache;
        private MediaPlayer musiquePlayer = new MediaPlayer(); // musique de fond
        private MediaPlayer effetPlayer = new MediaPlayer();   // sons des boutons
        string[] mots = new string[]
{
                 "SOLEIL", "PLAGE", "MUSIQUE", "VOYAGE", "MIRACLE","BANANE", "PIRATE", "CHOCOLAT", "AVION", "ECLAIR","CHIEN", "ORDINATEUR", "VOITURE", "MAISON", "LIVRE","MONTAGNE", "TELEPHONE", "BIBLIOTHEQUE", "ARBRE", "FLEUR","NUAGE", "POMME", "CITRON", "ECOLE", "JARDIN"
        };

        public MainWindow()

        {
            string musique = "Scandinavianz-Morning";
            InitializeComponent();
            JouerMusiqueDeFond(musique);
            motADeviner = motaleatoire(mots);
            motCache = motcacher(motADeviner);
            TB.Text = motCache;
        }
        private string motaleatoire(string[] mots)
        {
            string motchoisi = " ";
            Random random = new Random();
            int nbAleatoire = random.Next(0, 25);
            motchoisi = mots[nbAleatoire];
            return motchoisi;
        }
        private string motcacher(string deviner)
        {
            string cacher = "";
            int nblettre = 0;
            nblettre = deviner.Length;
            while (cacher.Length < nblettre)
            {
                cacher += "*";
            }
            return cacher;
        }
        private void BTN_Click(object sender, RoutedEventArgs e)

        {
            string son;
            Button btn = sender as Button;
            string lettre = btn.Content.ToString();
            bool bonneLettre;

            // On met à jour le mot caché avec la lettre testée
            motCache = VerifierLettre(motADeviner, motCache, lettre,out bonneLettre);
            TB.Text = motCache;
            if (bonneLettre)
            {
                son = "correct-356013";
                JouerEffetSon(son);
                btn.Background = Brushes.LightGreen;

            }
            else
            {              
                btn.Background = Brushes.IndianRed;
                MettreAJourImage();
            }
            // Vérifie si tout le mot est trouvé
            if (motCache == motADeviner)
            {
                son = "orchestral-win-331233";
                JouerEffetSon(son);
                MessageBox.Show("Bravo, tu as gagné !");
                Fin();
            }
        }


        private string VerifierLettre(string mot, string motCache, string lettre,out bool bonneLettre)
        {
            StringBuilder resultat = new StringBuilder(motCache);

            bool lettreTrouvee = false;
            bonneLettre = false;
            for (int i = 0; i < mot.Length; i++)
            {
                if (mot[i].ToString() == lettre)
                {
                    resultat[i] = mot[i];
                    lettreTrouvee = true;
                    bonneLettre = true;
                }
            }

            if (!lettreTrouvee)
            {
                string son = "negative_beeps-6008";
                JouerEffetSon(son);

            }

            return resultat.ToString();
        }
        private void JouerMusiqueDeFond(string son)
        {
                musiquePlayer.Open(new Uri(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Son", son + ".mp3"), UriKind.Absolute));
                musiquePlayer.MediaEnded += (s, e) => musiquePlayer.Position = TimeSpan.Zero; // loop
                musiquePlayer.Play();
        }
        private void JouerEffetSon(string son)
        {
                effetPlayer.Stop();
                effetPlayer.Close();

                string chemin = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Son", son + ".mp3");
                effetPlayer.Open(new Uri(chemin, UriKind.Absolute));
                effetPlayer.Play();
        }
        private void MettreAJourImage()
        {
            erreurs++; // incrémente à chaque erreur

            if (erreurs <= maxErreurs)
            {
                // pack URI vers la ressource
                string packUri = $"pack://application:,,,/Image/pendu{erreurs}.png";
                ImgPendu.Source = new BitmapImage(new Uri(packUri));
                Image[] coeurs = new Image[] { Imgcoeur1, Imgcoeur2, Imgcoeur3, Imgcoeur4, Imgcoeur5 };
                string uriCoeur = "pack://application:,,,/Image/coeurvide.png";
                BitmapImage coeurVide = new BitmapImage(new Uri(uriCoeur));

                int index = coeurs.Length - erreurs + 1; // inverse l’ordre
                if (index >= 0 && index < coeurs.Length)
                {
                    coeurs[index].Source = coeurVide;
                }
            }

            if (erreurs == maxErreurs)
            {
                string son;
                son = "verloren-89595";
                JouerEffetSon(son);
                MessageBox.Show("Game Over ! Le mot était : " + motADeviner);
                Fin();
            }
        }
        private void Fin()
        {
            MessageBoxResult resultat = MessageBox.Show(
              "Voulez-vous recommencer la partie ?", // texte de la question
              "Nouvelle partie",                     // titre de la fenêtre
              MessageBoxButton.YesNo,                // boutons Oui et Non
              MessageBoxImage.Question               // icône
              );
            if (resultat == MessageBoxResult.Yes)
            {
                ReinitialiserJeu();
            }
            else
            {
                this.Close();
            }
        }
        private void ReinitialiserJeu()
        {
            erreurs = 1;
            motADeviner = motaleatoire(mots); 
            motCache = motcacher(motADeviner);
            TB.Text = motCache;
            ImgPendu.Source = new BitmapImage(new Uri("pack://application:,,,/Image/pendu1.png"));
            string uriCoeur = "pack://application:,,,/Image/coeurnormal.png";
            ReinitialiserBoutons();
            Image[] coeurs = new Image[] { Imgcoeur1, Imgcoeur2, Imgcoeur3, Imgcoeur4, Imgcoeur5 };

            // Image du cœur plein
            string uriCoeurPlein = "pack://application:,,,/Image/coeurnormal.png";
            BitmapImage coeurPlein = new BitmapImage(new Uri(uriCoeurPlein));

            // Remplit tous les cœurs
            foreach (var coeur in coeurs)
            {
                coeur.Source = coeurPlein;
            }
        }
        private void ReinitialiserBoutons()
        {
            foreach (var enfant in GridButon.Children) 
            {
                if (enfant is Button btn)
                {
                    btn.IsEnabled = true;               
                    btn.Background = Brushes.LightGray;  
                }
            }
        }
    }

}