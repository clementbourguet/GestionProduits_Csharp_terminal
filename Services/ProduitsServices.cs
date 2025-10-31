using System;
using System.Collections.Generic;
using System.Linq;
using GestionProduits.Models;

namespace GestionProduits.Services
{
    /// <summary>
    /// Service gérant toutes les opérations CRUD sur les produits
    /// </summary>
    public class ProduitsServices
    {
        private readonly List<Produits> _Produits;
        private int _prochainId;

        /// <summary>
        /// Constructeur : initialise la liste et charge des données de test
        /// </summary>
        public ProduitsServices()
        {
            _Produits = new List<Produits>();
            _prochainId = 1;

            // Charge quelques données de démonstration
            ChargerDonneesTest();
        }
        /// <summary>
        /// Charge quelques produits de démonstration
        /// </summary>
        private void ChargerDonneesTest()
        {
            AjouterProduits("Laptop Dell XPS", "Ordinateur portable haute performance", 1299.99m, 5);
            AjouterProduits("Clavier mécanique", "Clavier gaming RGB", 89.99m, 15);
            AjouterProduits("Souris sans fil", "Souris ergonomique Bluetooth", 34.99m, 0);
            AjouterProduits("Écran 27 pouces", "Moniteur 4K IPS", 449.99m, 8);
        }
        /// <summary>
        /// CREATE : Ajoute un nouveau produit
        /// </summary>
        public Produits AjouterProduits(string name, string description, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Le nom est requis");

            if (price < 0)
                throw new ArgumentException("Le prix ne peut pas être négatif");

            var produits = new Produits
            {
                Id = _prochainId++,
                Name = name,
                Description = description,
                Price = price,
                Stock = stock
            };

            _Produits.Add(produits);
            return produits;
        }

        /// <summary>
        /// READ : Récupère tous les produits
        /// </summary>
        public List<Produits> ObtenirTousProduits()
        {
            return new List<Produits>(_Produits);
        }

        /// <summary>
        /// READ : Récupère un produit par son ID
        /// </summary>
        
        public Produits? ObtenirProduitParId(int Id)
        {
            // LINQ ; cherche le premier produit avec cet Id (ou null)
            return _Produits.FirstOrDefault(p => p.Id == Id);
        }

        //Update : met à jour un produit existant
        public bool ModifierProduit(int id, string name, string description, decimal price, int stock)
        {
            var produits = ObtenirProduitParId(id);

            if (produits == null)
                return false;
            //Mise à jour des propriétés
            produits.Name = name;
            produits.Description = description;
            produits.Price = price;
            produits.Stock = stock;

            return true;
        }

        /// <summary>
        /// DELETE : Supprime un produit
        /// </summary>
        /// 
        public bool SupprimerProduit(int id)
        {
            var produits = ObtenirProduitParId(id);

            if (produits == null)
                return false;

            _Produits.Remove(produits);
            return true;
        }

        /// <summary>
        /// Recherche des produits par nom (recherche partielle)
        /// </summary>
        /// 
        public List<Produits> RechercherParNom(string recherche)
        {
            return _Produits
                .Where(p => p.Name.Contains(recherche, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        /// <summary>
        /// Filtre les produits en rupture de stock
        /// </summary>
        public List<Produits> ObtenirProduitsEnRupture()
        {
            return _Produits
                .Where(p => p.Stock == 0)
                .ToList();
        }

        /// <summary>
        /// Filtre les produits par gamme de prix
        /// </summary>
        public List<Produits> FiltrerParPrix(decimal prixMin, decimal prixMax)
        {
            return _Produits
                .Where(p => p.Price >= prixMin && p.Price <= prixMax)
                .OrderBy(p => p.Price)
                .ToList();
        }
        /// <summary>
        /// Affiche des statistiques sur l'inventaire
        /// </summary>
        public void AfficherStatistiques()
        {
            Console.WriteLine("STATISTIQUES");
            Console.WriteLine($"Nombre total de produits : {_Produits.Count}");
            Console.WriteLine($"Produits en stock : {_Produits.Count(p => p.EstEnStock)}");
            Console.WriteLine($"Valeur totale du stock : {_Produits.Sum(p => p.Price * p.Stock):C}");

            if (_Produits.Any())
            {
                Console.WriteLine($"Prix moyen : {_Produits.Average(p => p.Price):C}");
                Console.WriteLine($"Stock total : {_Produits.Sum(p => p.Stock)} unités");
            }
        }
    }
}
