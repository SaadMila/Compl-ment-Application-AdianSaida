// See https://aka.ms/new-console-template for more information

//Console.WriteLine("Hello, World!");

namespace Exercice1
{
    public class Personnage
    {
        // Propriétés
        public string Nom { get; set; }
        public string Classe { get; set; } // Guerrier, Magicien, Archer
        public int PointsDeVie { get; set; }
        public int Niveau { get; set; }

        // Expérience accumulée (privée)
        private int _experience;

        // Constructeur qui initialise tous les attributs
        public Personnage(string nom, string classe, int pointsDeVie, int niveau)
        {
            Nom = nom;
            Classe = classe;
            PointsDeVie = pointsDeVie;
            Niveau = niveau;
           
        }

        // Méthode pour présenter le personnage
        public void Presenter()
        {
            Console.WriteLine($"Je suis {Nom}, un {Classe} de niveau {Niveau} avec {PointsDeVie} points de vie.");
        }

        // Méthode pour prendre de l'expérience
        public void PrendreExp(int exp)
        {
            _experience += exp;
            Console.WriteLine($"{Nom} gagne {exp} points d'expérience.");

            // Tant que l'expérience atteint 100, on augmente le niveau
            while (_experience >= 100)
            {
                _experience -= 100;
                Niveau++;
                Console.WriteLine($"{Nom} monte au niveau {Niveau} !");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Personnage héros = new Personnage("Spidou", "Guerrier", 100, 1);

            héros.Presenter();

            // Exemple d'acquisition d'expérience
            héros.PrendreExp(50);  // 50 points -> pas de montée de niveau
            héros.PrendreExp(60);  // 50+60 = 110 points -> niveau augmente à 2, reste 10 exp
            héros.PrendreExp(90); // +190 -> monte 2 niveaux (10+190=200), reste 0 exp
        }
    }
}