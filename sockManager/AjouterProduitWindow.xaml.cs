using StockManager.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StockManager
{

    public partial class AjouterProduitWindow : Window
    {

        public Produit? NouveauProduit { get; private set; }

        public AjouterProduitWindow()
        {
            InitializeComponent();
        }

        public AjouterProduitWindow(Produit produit):this()
        {
            NomTextBox.Text = produit.Nom;
            CategorieTextBox.Text = produit.Categorie;
            QuantiteTextBox.Text = produit.Quantite.ToString();
            PrixTextBox.Text = produit.PrixUnitaire.ToString();

            Title = "Ajouter un produit";
            AjouterButton.Content = "Enregistrer";
        }



        private void AjouterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NomTextBox.Text))
            {
                MessageBox.Show("veuillez saisir le nom du produit.", "Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;

            }

            if (string.IsNullOrWhiteSpace(CategorieTextBox.Text))
            {
                MessageBox.Show("veuillez saisir la categoririe.","Information",MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(QuantiteTextBox.Text, out int quantite))
            {
                MessageBox.Show("La quantite doit etre un nombre entier.","Erreur",MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if(!decimal.TryParse(PrixTextBox.Text , out decimal prix))

            {
                MessageBox.Show("Le prix doit etre un nombre valide.","Erreur",MessageBoxButton.OK,MessageBoxImage.Error);
                return;
            }

            if (quantite < 0)
            {
                MessageBox.Show("La quantite ne peut pas etre negative.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (prix<0)
            {
                MessageBox.Show("Le prix ne peux pas etre negatif.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if(NouveauProduit == null)

            {

                NouveauProduit = new Produit();
            }

            {
                NouveauProduit.Nom = NomTextBox.Text.Trim();
                NouveauProduit.Categorie = CategorieTextBox.Text.Trim();
                NouveauProduit.Quantite = quantite;
                NouveauProduit.PrixUnitaire = prix;
            };

            DialogResult = true;
        }

          private void AnnulerButton_Click(object sender, EventArgs e)
        {
            DialogResult = false;
        }
    }
}
