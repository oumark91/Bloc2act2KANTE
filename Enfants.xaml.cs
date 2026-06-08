using System;
using System.Data;
using System.Windows;
using MySql.Data.MySqlClient;

namespace Bloc2act2KANTE
{
    /// <summary>
    /// Logique d'interaction pour Enfants.xaml
    /// </summary>
    public partial class Enfants : Window
    {
        MySqlConnection Cn;

        public Enfants()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Cn = new MySqlConnection("server=127.0.0.1;uid=root;database=gesper");
            Cn.Open();
            LoadEnfant();
        }

        private void LoadEnfant()
        {
            MySqlCommand cmd = new MySqlCommand("SELECT * FROM enfant", Cn);
            MySqlDataReader dataR = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dataR);
            dataR.Close(); // Toujours fermer le reader après usage

            DgEnf.ItemsSource = dt.DefaultView;

            if (dt.Columns.Count >= 6)
            {
                DgEnf.Columns[0].Header = "numéro enfant";
                DgEnf.Columns[1].Header = "nom ";
                DgEnf.Columns[2].Header = "prénom ";
                DgEnf.Columns[3].Header = "Date de naissance";
                DgEnf.Columns[4].Header = "sexe";
                DgEnf.Columns[5].Header = "numéro salarié";
            }
        }

        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (DgEnf.SelectedItem != null)
            {
                DataRowView row = (DataRowView)DgEnf.SelectedItem;
                int idEnfant = Convert.ToInt32(row["ENF_Numero"]);

                MessageBoxResult result = MessageBox.Show("Voulez-vous supprimer cet enfant ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    if (Cn.State != ConnectionState.Open) Cn.Open();

                    string queryDelete = "DELETE FROM enfant WHERE ENF_Numero  = @id";
                    MySqlCommand cmd = new MySqlCommand(queryDelete, Cn);
                    cmd.Parameters.AddWithValue("@id", idEnfant);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Enfant supprimé avec succès !");
                    LoadEnfant();
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(TbxNom.Text) || string.IsNullOrWhiteSpace(TbxPrenom.Text))
                {
                    MessageBox.Show("Veuillez remplir les champs pour ajouter un enfant.");
                    return;
                }

                string queryInsert = "INSERT INTO enfant (ENF_Nom,ENF_Prenom,ENF_DateNaiss,ENF_Sexe,SAL_Numero) VALUES (@nom, @prenom, @dateNaiss, @sexe, @idSal)";
                MySqlCommand cmd = new MySqlCommand(queryInsert, Cn);
                cmd.Parameters.AddWithValue("@nom", TbxNom.Text.ToUpper());
                cmd.Parameters.AddWithValue("@prenom", TbxPrenom.Text);
                cmd.Parameters.AddWithValue("@dateNaiss", Datenaiss.SelectedDate.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@sexe", TbxSexe.Text.ToUpper());
                cmd.Parameters.AddWithValue("@idSal", TbxNumSal.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Enfant ajouté avec succès !");
                LoadEnfant();
            }
        }
    }
}