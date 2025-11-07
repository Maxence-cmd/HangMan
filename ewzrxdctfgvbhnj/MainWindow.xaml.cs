using System;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Timers;
using System.Windows.Threading;

namespace Pendu

{

    /// <summary>

    /// Interaction logic for MainWindow.xaml

    /// </summary>

    public partial class MainWindow : Window

    {
        private string difficulte;
        private DispatcherTimer timer;
        private int tempsRestant = 60;
        private int secondesEcoulees = 0;
        private int erreurs = 1;
        private int maxErreurs = 6;
        private string motADeviner;
        private string motCache;
        private MediaPlayer musiquePlayer = new MediaPlayer();
        private MediaPlayer effetPlayer = new MediaPlayer();
        string[] mots;
        string[] motsFaciles = new string[]
        {
            "CHAT", "LUNE", "SOLEIL", "ARBRE", "VOITURE", "POMME", "CHIEN", "MAISON", "MER", "FLEUR"
        };

        string[] motsMoyens = new string[]
        {
            "CHOCOLAT", "ORDINATEUR", "MUSIQUE", "VOYAGE", "BIBLIOTHEQUE", "TELEPHONE", "CITRON", "MONTAGNE", "JARDIN", "ELEPHANT"
        };

        string[] motsDifficiles = new string[]
        {
            "HIPPOPOTAME", "PHILOSOPHIE", "MICROPROCESSEUR", "ELECTRICITE", "CONSTITUTION", "BIBLIOTHECAIRE", "AERODYNAMIQUE", "PSYCHOLOGIE", "ARCHITECTURE", "METAMORPHOSE"
        };

        public MainWindow()

        {
            string musique = "Scandinavianz-Morning";
            InitializeComponent();
            difficulte = ChoisirDifficulte();
            ConfigurerDifficulte();
            JouerMusiqueDeFond(musique);
            motADeviner = motaleatoire(mots);
            motCache = motcacher(motADeviner);
            TB.Text = motCache;
            InitialiserTimer();
        }
        private string ChoisirDifficulte()
        {
            ChoixDiff fenetre = new ChoixDiff();
            bool? resultat = fenetre.ShowDialog();

            if (resultat == true)
                return fenetre.DifficulteChoisie;
            else
                return "Moyen"; 
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            tempsRestant--;
            TBTimer.Text = $"Temps restant : {tempsRestant} s";
            if (tempsRestant == 12)
            {
                string son = "Sonic 1 Music_ Drowning";
                JouerEffetSon(son);
            }
            if (tempsRestant <= 0)
            {
                timer.Stop();
                MessageBox.Show("Temps écoulé ! Game Over !");
                Fin();
            }
        }
        private void InitialiserTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            TBTimer.Text = $"Temps restant : {tempsRestant} s";
            timer.Start();
        }
        private string motaleatoire(string[] mots)
        {
            string motchoisi = " ";
            Random random = new Random();
            int nbAleatoire = random.Next(0, 10);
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

            motCache = VerifierLettre(motADeviner, motCache, lettre, out bonneLettre);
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
            if (motCache == motADeviner)
            {
                son = "orchestral-win-331233";
                JouerEffetSon(son);
                MessageBox.Show("Bravo, tu as gagné !");
                Fin();
            }
        }


        private string VerifierLettre(string mot, string motCache, string lettre, out bool bonneLettre)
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
            string chemin = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Son", son + ".mp3");
            effetPlayer.Open(new Uri(chemin, UriKind.Absolute));
            effetPlayer.Play();
        }
        private void MettreAJourImage()
        {
            erreurs++;

            if (erreurs <= maxErreurs)
            {
                string packUri = $"pack://application:,,,/Image/pendu{erreurs}.png";
                ImgPendu.Source = new BitmapImage(new Uri(packUri));
                Image[] coeurs = new Image[] { Imgcoeur1, Imgcoeur2, Imgcoeur3, Imgcoeur4, Imgcoeur5 };
                string uriCoeur = "pack://application:,,,/Image/coeurvide.png";
                BitmapImage coeurVide = new BitmapImage(new Uri(uriCoeur));

                int index = coeurs.Length - erreurs + 1;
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
            timer.Stop();
            MessageBoxResult resultat = MessageBox.Show(
              "Voulez-vous recommencer la partie ?",
              "Nouvelle partie",
              MessageBoxButton.YesNo,
              MessageBoxImage.Question
              );
            if (resultat == MessageBoxResult.Yes)
            {
                
                difficulte =ChoisirDifficulte();
                ConfigurerDifficulte();
                ReinitialiserJeu();
            }
            else
            {
                this.Close();
            }
        }

        private void ConfigurerDifficulte()
        {
            switch (difficulte)
            {
                case "Facile":
                    mots = motsFaciles;
                    tempsRestant = 90;
                    break;

                case "Moyen":
                    mots = motsMoyens;
                    tempsRestant = 60;
                    break;

                case "Difficile":
                    mots = motsDifficiles;
                    tempsRestant = 45;
                    break;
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
            string uriCoeurPlein = "pack://application:,,,/Image/coeurnormal.png";
            BitmapImage coeurPlein = new BitmapImage(new Uri(uriCoeurPlein));
            foreach (var coeur in coeurs)
            {
                coeur.Source = coeurPlein;
            }
            secondesEcoulees = 0;
            TBTimer.Text = "Temps : 0 s";
            timer.Start();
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