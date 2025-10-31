using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionProduits.Models
{
    /// <summary>
    /// Classe représentant un produit dans le système
    /// </summary>
    public class Produits
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public DateTime DateCreation { get; set; }
        public bool EstEnStock => Stock > 0;

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public Produits()
        {
            DateCreation = DateTime.Now;
        }

        /// <summary>
        /// Constructeur avec paramètres
        /// </summary>

        public Produits(int id, string nom, decimal prix, int stock)
        {
            Id = id;
            Name = nom;
            Price = prix;
            Stock = stock;
            DateCreation = DateTime.Now;
        }

        /// <summary>
        /// Affiche les informations du produit de manière formatée
        /// </summary>
        public override string ToString()
        {
            return $"[{Id}] {Name} - {Price:C} - Stock: {Stock} - {(EstEnStock ? "Disponible" : "Rupture")}";
        }
    }
}
