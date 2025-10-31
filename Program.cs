using GestionProduits.Models;
using GestionProduits.Services;
using System;
using System.ComponentModel;
using System.Linq;
using System.Globalization;


namespace GestionProduits
{
    class Program
    {
        static ProduitsServices _service = new ProduitsServices();
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Threading.Thread.CurrentThread.CurrentCulture = new CultureInfo("fr-FR");


            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║   SYSTÈME DE GESTION DE PRODUITS      ║");
            Console.WriteLine("║        Back-Office v1.0               ║");
            Console.WriteLine("╚════════════════════════════════════════╝\n");

            bool Continuer = true;

            //boucle principale de l'Application
            while (Continuer)
            {
                AfficherMenu();
                string choix = Console.ReadLine() ?? "";

                try
                {
                    switch (choix)
                    {
                        case "1":
                            ListerProduits();
                            break;
                        case "2":
                            AjouterNouveauProduit();
                            break;
                        case "3":
                            ModifierProduit();
                            break;
                        case "4":
                            SupprimerProduit();
                            break;
                        case "5":
                            RechercherProduits();
                            break;
                        case "6":
                            AfficherProduitsEnRupture();
                            break;
                        case "7":
                            FiltrerParPrix();
                            break;
                        case "8":
                            _service.AfficherStatistiques();
                            break;
                        case "0":
                            Continuer = false;
                            Console.WriteLine("\n👋 Au revoir !");
                            break;
                        default:
                            Console.WriteLine("❌ Choix invalide");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Erreur : {ex.Message}");
                }
                if (Continuer)
                {
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }

        static void AfficherMenu()
        {
            Console.Clear();
            Console.WriteLine("\n📋 MENU PRINCIPAL");
            Console.WriteLine("─────────────────────────────────");
            Console.WriteLine("1. Lister tous les produits");
            Console.WriteLine("2. Ajouter un produit");
            Console.WriteLine("3. Modifier un produit");
            Console.WriteLine("4. Supprimer un produit");
            Console.WriteLine("5. Rechercher par nom");
            Console.WriteLine("6. Produits en rupture");
            Console.WriteLine("7. Filtrer par prix");
            Console.WriteLine("8. Afficher les statistiques");
            Console.WriteLine("0. Quitter");
            Console.WriteLine("─────────────────────────────────");
            Console.Write("Votre choix : ");
        }

        static void ListerProduits()
        {
            var produits = _service.ObtenirTousProduits();

            Console.WriteLine("\n📦 LISTE DES PRODUITS");
            Console.WriteLine("─────────────────────────────────");

            if (!produits.Any())
            {
                Console.WriteLine("Aucun produit trouvé.");
                return;
            }

            foreach (var p in produits)
            {
                Console.WriteLine(p);
            }
        }
        static void AjouterNouveauProduit()
        {
            Console.WriteLine("\n➕ AJOUTER UN PRODUIT");
            Console.WriteLine("─────────────────────────────────");

            Console.Write("Nom : ");
            string nom = Console.ReadLine() ?? "";

            Console.Write("Description : ");
            string description = Console.ReadLine() ?? "";

            Console.Write("Prix : ");
            decimal prix = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Stock : ");
            int stock = int.Parse(Console.ReadLine() ?? "0");

            var produit = _service.AjouterProduits(nom, description, prix, stock);
            Console.WriteLine($"✅ Produit ajouté avec l'ID {produit.Id}");
        }

        static void ModifierProduit()
        {
            Console.WriteLine("\n✏️  MODIFIER UN PRODUIT");
            Console.WriteLine("─────────────────────────────────");

            Console.Write("ID du produit : ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            var produit = _service.ObtenirProduitParId(id);
            if (produit == null)
            {
                Console.WriteLine("❌ Produit introuvable");
                return;
            }

            Console.WriteLine($"Produit actuel : {produit}");

            Console.Write($"Nouveau nom ({produit.Name}) : ");
            string nom = Console.ReadLine() ?? produit.Name;

            Console.Write($"Nouvelle description ({produit.Description}) : ");
            string description = Console.ReadLine() ?? produit.Description;

            Console.Write($"Nouveau prix ({produit.Price}) : ");
            decimal prix = decimal.Parse(Console.ReadLine() ?? produit.Price.ToString());

            Console.Write($"Nouveau stock ({produit.Stock}) : ");
            int stock = int.Parse(Console.ReadLine() ?? produit.Stock.ToString());

            if (_service.ModifierProduit(id, nom, description, prix, stock))
                Console.WriteLine("✅ Produit modifié avec succès");
        }
        static void SupprimerProduit()
        {
            Console.WriteLine("\n🗑️  SUPPRIMER UN PRODUIT");
            Console.WriteLine("─────────────────────────────────");

            Console.Write("ID du produit : ");
            int id = int.Parse(Console.ReadLine() ?? "0");

            var produit = _service.ObtenirProduitParId(id);
            if (produit == null)
            {
                Console.WriteLine("❌ Produit introuvable");
                return;
            }

            Console.WriteLine($"Produit : {produit}");
            Console.Write("Confirmer la suppression ? (o/n) : ");

            if (Console.ReadLine()?.ToLower() == "o")
            {
                if (_service.SupprimerProduit(id))
                    Console.WriteLine("✅ Produit supprimé");
            }
        }

        static void RechercherProduits()
        {
            Console.WriteLine("\n🔍 RECHERCHER PAR NOM");
            Console.WriteLine("─────────────────────────────────");

            Console.Write("Recherche : ");
            string recherche = Console.ReadLine() ?? "";

            var resultats = _service.RechercherParNom(recherche);

            if (!resultats.Any())
            {
                Console.WriteLine("Aucun résultat trouvé.");
                return;
            }

            Console.WriteLine($"\n{resultats.Count} produit(s) trouvé(s) :");
            foreach (var p in resultats)
            {
                Console.WriteLine(p);
            }
        }

        static void AfficherProduitsEnRupture()
        {
            var produits = _service.ObtenirProduitsEnRupture();

            Console.WriteLine("\n⚠️  PRODUITS EN RUPTURE DE STOCK");
            Console.WriteLine("─────────────────────────────────");

            if (!produits.Any())
            {
                Console.WriteLine("✅ Tous les produits sont en stock !");
                return;
            }

            foreach (var p in produits)
            {
                Console.WriteLine(p);
            }
        }

        static void FiltrerParPrix()
        {
            Console.WriteLine("\n💰 FILTRER PAR PRIX");
            Console.WriteLine("─────────────────────────────────");

            Console.Write("Prix minimum : ");
            decimal prixMin = decimal.Parse(Console.ReadLine() ?? "0");

            Console.Write("Prix maximum : ");
            decimal prixMax = decimal.Parse(Console.ReadLine() ?? "999999");

            var resultats = _service.FiltrerParPrix(prixMin, prixMax);

            if (!resultats.Any())
            {
                Console.WriteLine("Aucun produit dans cette gamme de prix.");
                return;
            }

            Console.WriteLine($"\n{resultats.Count} produit(s) trouvé(s) :");
            foreach (var p in resultats)
            {
                Console.WriteLine(p);
            }
        }
    }
}
