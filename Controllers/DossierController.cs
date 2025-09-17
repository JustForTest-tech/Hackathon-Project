using MIC1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace MIC1.Controllers
{
    public class DossierController : Controller
    {
        private static List<Patient> patients;

        public DossierController()
        {
            if (patients == null)
            {
                patients = new List<Patient>
                {
                    new Patient { Id = 1, Nom = "Jean Dupont", Dossiers = new List<DossierMedical>() }
                };
            }
        }

        public IActionResult Index()
        {
            return View();
        }

        // Affichage du formulaire pour ajouter un fichier
        [HttpGet]
        public IActionResult Nouveau()
        {
            ViewBag.Categories = new List<string> { "Ordonnance", "Imagerie", "Compte rendu", "Diagnostic" };
            return View();
        }

        // Enregistrer un fichier dans un dossier
        [HttpPost]
        public async Task<IActionResult> Nouveau(IFormFile fichier, string categorie)
        {
            // Vérifier si le fichier et la catégorie sont présents
            if (fichier == null || fichier.Length == 0 || string.IsNullOrEmpty(categorie))
            {
                ViewBag.Categories = new List<string> { "Ordonnance", "Imagerie", "Compte rendu", "Diagnostic" };
                ModelState.AddModelError("", "Le fichier et la catégorie sont requis.");
                return View();
            }

            // Créer un nom de fichier unique pour éviter les conflits
            string fichierNom = Path.GetFileName(fichier.FileName);
            string fichierExtension = Path.GetExtension(fichier.FileName);

            // Créer un dossier si ce n'est pas déjà fait
            string dossierPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "dossiers");
            if (!Directory.Exists(dossierPath))
            {
                Directory.CreateDirectory(dossierPath);
            }

            // Créer un nom de fichier unique avec un timestamp
            string fichierPath = Path.Combine(dossierPath, $"{DateTime.Now.Ticks}_{fichierNom}");

            // Sauvegarder le fichier sur le disque
            using (var stream = new FileStream(fichierPath, FileMode.Create))
            {
                await fichier.CopyToAsync(stream);
            }

            // Ajouter le fichier au dossier médical du patient
            var patient = patients.FirstOrDefault(p => p.Nom.Equals("Jean Dupont", StringComparison.OrdinalIgnoreCase));
            if (patient == null)
            {
                patient = new Patient { Id = 1, Nom = "Jean Dupont", Dossiers = new List<DossierMedical>() };
                patients.Add(patient);
            }

            var dossier = new DossierMedical
            {
                Id = patient.Dossiers.Count + 1,
                Categorie = categorie,
                FichierNom = fichierNom,        // Le nom du fichier
                FichierChemin = fichierPath,    // Le chemin du fichier
                DateCreation = DateTime.Now
            };
            patient.Dossiers.Add(dossier);

            return RedirectToAction("Index");
        }


        // Affichage des dossiers d'un patient
        [HttpGet]
        public IActionResult Rechercher()
        {
            return View(patients);
        }

        // Afficher les dossiers d'un patient spécifique
        [HttpGet]
        public IActionResult AfficherDossiers(int patientId, string categorie = null)
        {
            var patient = patients.FirstOrDefault(p => p.Id == patientId);
            if (patient == null)
            {
                return NotFound();
            }

            ViewBag.CategorieSelectionnee = categorie;
            return View(patient);
        }

        // Télécharger un fichier spécifique d'un dossier médical
        [HttpGet]
        public IActionResult TelechargerFichier(int dossierId)
        {
            // Chercher le dossier spécifique du patient
            var dossier = patients.SelectMany(p => p.Dossiers).FirstOrDefault(d => d.Id == dossierId);
            if (dossier == null || !System.IO.File.Exists(dossier.FichierChemin))
            {
                return NotFound();
            }

            // Retourner le fichier en tant que réponse HTTP
            var fileBytes = System.IO.File.ReadAllBytes(dossier.FichierChemin);
            return File(fileBytes, "application/octet-stream", dossier.FichierNom);
        }

        // Supprimer un fichier spécifique d'un dossier médical
        [HttpPost]
        public IActionResult SupprimerFichier(int dossierId)
        {
            // Chercher le dossier spécifique du patient
            var dossier = patients.SelectMany(p => p.Dossiers).FirstOrDefault(d => d.Id == dossierId);
            if (dossier == null || !System.IO.File.Exists(dossier.FichierChemin))
            {
                return NotFound();
            }

            // Supprimer le fichier du disque
            System.IO.File.Delete(dossier.FichierChemin);

            // Supprimer le dossier médical
            var patient = patients.FirstOrDefault(p => p.Dossiers.Contains(dossier));
            if (patient != null)
            {
                patient.Dossiers.Remove(dossier);
            }

            return RedirectToAction("AfficherDossiers", new { patientId = patient.Id });
        }
    }
}
