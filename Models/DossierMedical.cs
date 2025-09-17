public class DossierMedical
{
    public int Id { get; set; }
    public string Categorie { get; set; }
    public string FichierNom { get; set; } // Nom du fichier
    public string FichierChemin { get; set; } // Chemin absolu du fichier
    public DateTime DateCreation { get; set; }
}
