using System.Windows;
using System.Collections.Generic;
using StockManager.Models;
using System.IO.Enumeration;

namespace StockManager
{
    public partial class MainWindow : Window
    {

        private List<Produit> produits;

        public MainWindow()
        {
            InitializeComponent();

            produits = new List<Produit>

            {
                new Produit
                {
                    Id = 1,
                    Nom = "Ordinateur HP",
                    Categorie = "Informatique",
                    Quantite = 10,
                    PrixUnitaire = 350000
                },

                new Produit
                {
                    Id = 2,
                    Nom = "Souris Logitech",
                    Categorie = "Accessoires",
                    Quantite = 25,
                    PrixUnitaire = 15000
                },

                new Produit
                {
                    Id = 3,
                    Nom = "Clavier",
                    Categorie = "Accessoires",
                    Quantite = 15,
                    PrixUnitaire = 20000
                },

                 new Produit
                {
                    Id = 4,
                    Nom = "Console de jeux",
                    Categorie = "Accessoires",
                    Quantite = 15,
                    PrixUnitaire = 200000
                },

                new Produit
                {
                    Id = 5,
                    Nom = "USB drive",
                    Categorie = "Accessoires",
                    Quantite = 5,
                    PrixUnitaire = 30000
                }

            };

             ProduitsDataGrid.ItemsSource = produits;
         }


         private void AjouterButton_Click(object sender, RoutedEventArgs e)
        {
            AjouterProduitWindow fenetre = new AjouterProduitWindow();

            fenetre.Owner = this;

            bool? resultat = fenetre.ShowDialog();

            if (resultat == true && fenetre.NouveauProduit != null)

            {
                fenetre.NouveauProduit.Id = produits.Count + 1;

                produits.Add(fenetre.NouveauProduit);

                ProduitsDataGrid.Items.Refresh();
            }
        }


        private void SupprimerButton_Click(object sender, RoutedEventArgs e)
        {   
                if (ProduitsDataGrid.SelectedItem == null)

                {
                    MessageBox.Show(
                        "Veuillez sélectionner un produit à supprimer.",
                        "Information",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                Produit produitSelectionne = (Produit)ProduitsDataGrid.SelectedItem;

                MessageBoxResult confirmation = MessageBox.Show(
                    $"Voulez-vous vraiment supprimer le produit \"{produitSelectionne.Nom}\" ?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (confirmation == MessageBoxResult.Yes)
                {
                    produits.Remove(produitSelectionne);

                    ProduitsDataGrid.Items.Refresh();
                }
            }


        private void ModifierButton_Click(object sender , RoutedEventArgs e)
        {
            if (ProduitsDataGrid.SelectedItem == null) 
            {
                MessageBox.Show("veuillez saisir un message a modifier svp.", "Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }

            Produit produitSelectionne = (Produit)ProduitsDataGrid.SelectedItem;

            AjouterProduitWindow fenetre = new AjouterProduitWindow();
            fenetre.Owner = this;
            bool? resultat = fenetre.ShowDialog();

            if (resultat == true)
            {
                ProduitsDataGrid.Items.Refresh();
            }

        }

    }
}
