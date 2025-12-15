// See https://aka.ms/new-console-template for more information

//Console.WriteLine("Hello, World!");

ValidateurNrn.Valider("85051822361"); // Valide
ValidateurNrn.Valider("85131822361"); // Invalide (mois 13)
ValidateurNrn.Valider("85051832361"); // Invalide (jour 32)
ValidateurNrn.Valider("8505182236");  // Invalide (10 chiffres)

public class ValidateurNrn {
    public static bool Valider(string? nrn) {
        // Vérifier la longueur
        if (nrn == null || nrn.Length != 11) {
            Console.WriteLine(" Le NRN doit contenir 11 chiffres");
            return false;
        }
        
        // Vérifier que ce sont tous des chiffres
        for (int i = 0; i < 11; i++) {
            if (!char.IsDigit(nrn[i])) {
                Console.WriteLine(" Le NRN doit contenir uniquement des chiffres");
                return false;
            }
        }
        
        // Extraire les parties
        string mois = nrn.Substring(2, 2);
        string jour = nrn.Substring(4, 2);
        string checksum = nrn.Substring(9, 2);
        
        int moisInt = int.Parse(mois);
        int jourInt = int.Parse(jour);
        
        // Vérifier le mois
        if (moisInt < 1 || moisInt > 12) {
            Console.WriteLine(" Le mois doit être entre 01 et 12");
            return false;
        }
        
        // Vérifier le jour
        if (jourInt < 1 || jourInt > 31) {
            Console.WriteLine(" Le jour doit être entre 01 et 31");
            return false;
        }
        
        // Vérifier le checksum
        string nrnSansChecksum = nrn.Substring(0, 9);
        long nombreNrn = long.Parse(nrnSansChecksum);
        int checksumCalcule = (97 - (int)(nombreNrn % 97));
        int checksumFourni = int.Parse(checksum);
        
        if (checksumCalcule != checksumFourni) {
            Console.WriteLine($"Checksum invalide (obtenu {checksumCalcule}, fourni {checksumFourni})");
            return false;
        }
        
        Console.WriteLine("NRN valide!");
        return true;
    }
}

// Utilisation