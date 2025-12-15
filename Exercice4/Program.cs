// See https://aka.ms/new-console-template for more information

//Console.WriteLine("Hello, World!");
using global::System;
using System.Collections.Generic;

public class Produit
{
    public string Nom { get; set; }
    public decimal Prix { get; set; }
    public int Stock { get; set; }

    public Produit(string nom, decimal prix, int stock)
    {
        Nom = nom;
        Prix = prix;
        Stock = stock;
    }

    public void AjouterStock(int quantite)
    {
        if (quantite > 0)
        {
            Stock += quantite;
            System.Console.WriteLine($" {quantite} unité(s) ajoutée(s) à {Nom}");
        }
    }

    public bool RetirerStock(int quantite)
    {
        if (quantite <= 0) return false;
        if (quantite > Stock) return false;

        Stock -= quantite;
        return true;
    }

    public decimal Acheter(int quantite)
    {
        if (quantite <= 0 || quantite > Stock) return -1;

        decimal total = quantite * Prix;
        RetirerStock(quantite);
        return total;
    }
}

public class Magasin
{
    public string Nom { get; set; }
    private System.Collections.Generic.List<global::Produit> produits = new System.Collections.Generic.List<global::Produit>();

    public Magasin(string nom)
    {
        Nom = nom;
    }

    public void AjouterProduit(global::Produit p)
    {
        produits.Add(p);
        System.Console.WriteLine($" {p.Nom} ajouté au magasin");
    }

    public void AfficherProduits()
    {
        System.Console.WriteLine($"\n Produits du magasin {Nom}:");
        foreach (var produit in produits)
        {
            System.Console.WriteLine($"  - {produit.Nom} : {produit.Prix}€ (Stock: {produit.Stock})");
        }
    }

    public global::Produit TrouverProduit(string nom)
    {
        foreach (var produit in produits)
        {
            if (produit.Nom == nom)
                return produit;
        }
        return null;
    }
}

// Utilisation

internal class Program
{
    public static void Main(string[] args)
    {
        Magasin magasin = new global::Magasin("Supermarché");
        global::Produit pommes = new global::Produit("Pommes", 2.50m, 50);
        global::Produit pain = new global::Produit("Pain", 1.20m, 30);

        magasin.AjouterProduit(pommes);
        magasin.AjouterProduit(pain);
        magasin.AfficherProduits();

        global::Produit p = magasin.TrouverProduit("Pommes");
        if (p != null)
        {
            decimal prix = p.Acheter(5);
            System.Console.WriteLine($"Total : {prix}€");
        }

        magasin.AfficherProduits();
    }
}
