using Microsoft.EntityFrameworkCore;
using StockManager.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockManager.Data
{
    public class StockDbContext: DbContext
    {
        public DbSet<Produit> Produits { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) 
        {
            optionsBuilder.UseSqlite("Data Source = stockmanager.db");
        }
    }
}
