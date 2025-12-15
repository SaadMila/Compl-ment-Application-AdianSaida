// See https://aka.ms/new-console-template for more information

//Console.WriteLine("Hello, World!");

Classe classe = new Classe("2e année");

Etudiant e1 = new Etudiant("Alice", "001");
e1.AjouterNote(18);
e1.AjouterNote(16);
e1.AjouterNote(19);

Etudiant e2 = new Etudiant("Bob", "002");
e2.AjouterNote(10);
e2.AjouterNote(11);
e2.AjouterNote(13);

Etudiant e3 = new Etudiant("Charlie", "003");
e3.AjouterNote(8);
e3.AjouterNote(9);
e3.AjouterNote(7);

classe.AjouterEtudiant(e1);
classe.AjouterEtudiant(e2);
classe.AjouterEtudiant(e3);

classe.AfficherTous();

public class Etudiant
{
    public string Nom { get; set; }
    public string Matricule { get; set; }
    private List<decimal> _notes = new List<decimal>();

    public Etudiant(string nom, string matricule)
    {
        Nom = nom;
        Matricule = matricule;
    }

    public void AjouterNote(decimal note)
    {
        if (note >= 0 && note <= 20)
        {
            _notes.Add(note);
            Console.WriteLine($"Note {note} ajoutée à {Nom}");
        }
        else
        {
            Console.WriteLine("La note doit être entre 0 et 20");
        }
    }

    public decimal CalculerMoyenne()
    {
        if (_notes.Count == 0) return 0;

        decimal somme = 0;
        foreach (decimal note in _notes)
        {
            somme += note;
        }
        return somme / _notes.Count;
    }

    public bool Reussi()
    {
        return CalculerMoyenne() >= 12;
    }

    public void Afficher()
    {
        decimal moyenne = CalculerMoyenne();
        string statut = Reussi() ? "Réussi" : " Échoué";
        Console.WriteLine($"{Nom} ({Matricule}) - Moyenne: {moyenne:F2} - {statut}");
    }
}

public class Classe
{
    public string Nom { get; set; }
    private List<Etudiant> _etudiants = new List<Etudiant>();

    public Classe(string nom)
    {
        Nom = nom;
    }

    public void AjouterEtudiant(Etudiant e)
    {
        _etudiants.Add(e);
    }

    public decimal MoyenneClasse()
    {
        if (_etudiants.Count == 0) return 0;

        decimal somme = 0;
        foreach (Etudiant e in _etudiants)
        {
            somme += e.CalculerMoyenne();
        }
        return somme / _etudiants.Count;
    }

    public Etudiant? MeilleurEtudiant()
    {
        if (_etudiants.Count == 0) return null;

        Etudiant meilleur = _etudiants[0];
        foreach (Etudiant e in _etudiants)
        {
            if (e.CalculerMoyenne() > meilleur.CalculerMoyenne())
            {
                meilleur = e;
            }
        }
        return meilleur;
    }

    public int NbReussis()
    {
        int compte = 0;
        foreach (Etudiant e in _etudiants)
        {
            if (e.Reussi())
                compte++;
        }
        return compte;
    }

    public void AfficherTous()
    {
        Console.WriteLine($"\n Classe : {Nom}");
        Console.WriteLine("=== Étudiants ===");

        foreach (Etudiant e in _etudiants)
        {
            e.Afficher();
        }

        Console.WriteLine($"\nMoyenne de classe : {MoyenneClasse():F2}");
        Console.WriteLine($"Réussis : {NbReussis()}/{_etudiants.Count}");

        Etudiant? meilleur = MeilleurEtudiant();
        if (true)
            Console.WriteLine($"Meilleur étudiant : {meilleur?.Nom}");
    }
}

