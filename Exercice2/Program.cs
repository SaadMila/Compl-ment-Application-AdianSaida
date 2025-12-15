// See https://aka.ms/new-console-template for more information

//Console.WriteLine("Hello, World!");

namespace Exercice2;

public class CompteBancaire {
    public string Titulaire { get; set; }
    public string NumeroCompte { get; set; }
    private decimal _solde;
    
    public decimal Solde {
        get { return _solde; }
    }
    
    public CompteBancaire(string titulaire, 
        string numeroCompte, 
        decimal soldeInitial) {
        Titulaire = titulaire;
        NumeroCompte = numeroCompte;
        _solde = soldeInitial;
    }
    
    public void Deposer(decimal montant) {
        if (montant <= 0) {
            Console.WriteLine("Montant invalide");
            return;
        }
        
        _solde += montant;
        Console.WriteLine($" Dépôt de {montant}€ effectué");
    }
    
    public void Retirer(decimal montant) {
        if (montant <= 0) {
            Console.WriteLine(" Montant invalide");
            return;
        }
        
        if (montant > _solde) {
            Console.WriteLine("Solde insuffisant");
            return;
        }
        
        _solde -= montant;
        Console.WriteLine($"Retrait de {montant}€ effectué");
    }
    
    public void AfficherSolde() {
        Console.WriteLine($"Compte {NumeroCompte} - {Titulaire}");
        Console.WriteLine($"Solde : {_solde}€");
    }
}

// Utilisation

internal static class Program
{
    public static void Main(string[] args)
    {
        CompteBancaire compte = new CompteBancaire("Jean", "123456", 1000);
        compte.AfficherSolde();
        compte.Deposer(1500);
        compte.Retirer(200);
        compte.Retirer(12000); // Échec
        compte.AfficherSolde();
    }
}