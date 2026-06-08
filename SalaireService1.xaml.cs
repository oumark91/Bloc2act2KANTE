using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;
using Dapper;

namespace Bloc2act2KANTE
{
    /// <summary>
    /// Logique d'interaction pour SalaireService1.xaml
    /// </summary>
    public partial class SalaireService1 : Window
    {
        private MySqlConnection Cn;
        public static List<Salarie> LesSalaries;
        public SalaireService1()
        {
            InitializeComponent();
            
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Cn = new MySqlConnection("server=127.0.0.1;uid=root;database=gesper");
                LesSalaries = Cn.Query<Salarie>("SELECT SER_Numero FROM service;").ToList();
            }
            catch (Exception Ex) { MessageBox.Show(Ex.Message); CmbSer.Items.Clear(); }

            foreach (Salarie UnSalarie in LesSalaries)
            {
                CmbSer.Items.Add(UnSalarie.SER_Numero);
            }
        }

        private void CmbSer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbSer.SelectedIndex == -1) return;
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            try
            {
                Cn = new MySqlConnection("server=127.0.0.1;uid=root;database=gesper");
                DgSPSer.ItemsSource = Cn.Query<Salarie>("SELECT * FROM salarie WHERE SER_Numero = " + (CmbSer.SelectedIndex + 1) + ";");

                if (DgSPSer.Columns.Count > 0)
                {
                    DgSPSer.Columns[0].Header = "numéro salarié";
                    DgSPSer.Columns[1].Header = "nom salarié";
                    DgSPSer.Columns[2].Header = "prénom salarié";
                    DgSPSer.Columns[3].Header = "Cadre";
                    DgSPSer.Columns[4].Header = "salaire";
                    DgSPSer.Columns[5].Header = "service";
                }

                int res = Cn.QuerySingle<int>("SELECT count(*) FROM salarie WHERE SER_Numero = " + (CmbSer.SelectedIndex + 1) + ";");
                lblNbS.Content = "le nombre de salarié est de : " + res;
                Cn.Close();
            }
            catch (Exception Ex) { MessageBox.Show(Ex.Message); }
        }

        private void DgSPSer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Salarie salarieSelectionne = DgSPSer.SelectedItem as Salarie;
            if (salarieSelectionne != null)
            {
                TxtNom.Text = salarieSelectionne.SAL_Nom;
                TxtPrenom.Text = salarieSelectionne.SAL_Prenom;
                TxtSalaire.Text = salarieSelectionne.SAL_Salaire.ToString();

                ChkCadre.IsChecked = (salarieSelectionne.SAL_Cadre == "1");
            }
        }

        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (CmbSer.SelectedItem == null || string.IsNullOrWhiteSpace(TxtNom.Text) || string.IsNullOrWhiteSpace(TxtPrenom.Text))
            {
                MessageBox.Show("Veuillez sélectionner un service et remplir le Nom et le Prénom.");
                return;
            }

            int numService = Convert.ToInt32(CmbSer.SelectedItem);
            double.TryParse(TxtSalaire.Text, out double salaire);
            string statutCadre = (ChkCadre.IsChecked == true) ? "O" : "N";

            try
            {
                Cn = new MySqlConnection("server=127.0.0.1;uid=root;database=gesper");
                Cn.Open();
                string sql = "INSERT INTO salarie (SAL_Nom, SAL_Prenom, SAL_Cadre, SAL_Salaire, SER_Numero) VALUES (@nom, @prenom, @cadre, @salaire, @idSer);";
                Cn.Execute(sql, new { nom = TxtNom.Text.ToUpper(), prenom = TxtPrenom.Text, cadre = statutCadre, salaire = salaire, idSer = numService });
                Cn.Close();

                MessageBox.Show("Salarié ajouté avec succès !");
                RefreshGrid();
            }
            catch (Exception Ex) { MessageBox.Show(Ex.Message); }
        }

        // BOUTON MODIFIER
        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            Salarie salarieSelectionne = DgSPSer.SelectedItem as Salarie;
            if (salarieSelectionne == null)
            {
                MessageBox.Show("Veuillez d'abord sélectionner un salarié dans le tableau.");
                return;
            }

            double.TryParse(TxtSalaire.Text, out double salaire);
            string statutCadre = (ChkCadre.IsChecked == true) ? "O" : "N";

            try
            {
                Cn = new MySqlConnection("server=127.0.0.1;uid=root;database=gesper");
                Cn.Open();
                string sql = "UPDATE salarie SET SAL_Nom = @nom, SAL_Prenom = @prenom, SAL_Cadre = @cadre, SAL_Salaire = @salaire WHERE SAL_Numero = @idSal;";
                Cn.Execute(sql, new { nom = TxtNom.Text.ToUpper(), prenom = TxtPrenom.Text, cadre = statutCadre, salaire = salaire, idSal = salarieSelectionne.SAL_Numero });
                Cn.Close();

                MessageBox.Show("Les modifications ont été enregistrées !");
                RefreshGrid();
            }
            catch (Exception Ex) { MessageBox.Show(Ex.Message); }
        }

        private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Salarie salarieSelectionne = DgSPSer.SelectedItem as Salarie;
            if (salarieSelectionne == null)
            {
                MessageBox.Show("Sélectionnez le salarié à supprimer dans le tableau.");
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Supprimer définitivement {salarieSelectionne.SAL_Prenom} {salarieSelectionne.SAL_Nom} ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    Cn = new MySqlConnection("server=127.0.0.1;uid=root;database=gesper");
                    Cn.Open();
                    string sql = "DELETE FROM salarie WHERE SAL_Numero = @idSal;";
                    Cn.Execute(sql, new { idSal = salarieSelectionne.SAL_Numero });
                    Cn.Close();

                    MessageBox.Show("Salarié supprimé.");
                    RefreshGrid();
                }
                catch (Exception Ex) { MessageBox.Show(Ex.Message); }
            }
        }
    }
}
