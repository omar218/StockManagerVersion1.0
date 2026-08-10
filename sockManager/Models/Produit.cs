using System;
using System.Collections.Generic;
using System.Text;

namespace StockManager.Models
{
    public  class Produit
    {
        public int Id { get ; set; }
        public string Nom { get; set; } = string.Empty;

        public string Categorie { get; set; }

        public int Quantite { get; set; }

        public decimal PrixUnitaire { get; set; }
        
    }
}
