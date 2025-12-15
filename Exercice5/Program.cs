// See https://aka.ms/new-console-template for more information

//Console.WriteLine("Hello, World!");


namespace Exercice5
{
    public class Animal
    {
        public string Nom { get; set; }

        public Animal(string nom)
        {
            Nom = nom;
        }

        public virtual void FaireBruit()
        {
            Console.WriteLine($"{Nom} fait un bruit");
        }

        public void Manger(string nourriture)
        {
            Console.WriteLine($"{Nom} mange {nourriture}");
        }
    }

    public class Chien : Animal
    {
        public Chien(string nom) : base(nom) { }

        public override void FaireBruit()
        {
            Console.WriteLine($"{Nom} : Woof! Woof!");
        }
    }

    public class Chat : Animal
    {
        public Chat(string nom) : base(nom) { }

        public override void FaireBruit()
        {
            Console.WriteLine($"{Nom} : Miaou! ");
        }
    }

    public class Oiseau : Animal
    {
        public string Couleur { get; set; }

        public Oiseau(string nom, string couleur)
            : base(nom)
        {
            Couleur = couleur;
        }

        public override void FaireBruit()
        {
            Console.WriteLine($"{Nom} ({Couleur}) : Piou piou!");
        }
    }

    class Program
    {
        static void Main()
        {
            Animal[] animaux = new Animal[4];
            animaux[0] = new Chien("Rex");
            animaux[1] = new Chat("Minou");
            animaux[2] = new Oiseau("Tweety", "Jaune");
            animaux[3] = new Chien("Milla");

            Console.WriteLine(" Concert d'animaux :\n");

            foreach (Animal animal in animaux)
            {
                animal.FaireBruit();
                animal.Manger("sa nourriture");
                Console.WriteLine();
            }
        }
    }
}