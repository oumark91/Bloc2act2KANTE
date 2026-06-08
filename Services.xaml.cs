using MySql.Data.MySqlClient;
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
using Dapper;

namespace Bloc2act2KANTE
{
    /// <summary>
    /// Logique d'interaction pour Services.xaml
    /// </summary>
    public partial class Services : Window
    {
        
        MySqlConnection Cn;
        int postActuel = 0;

        public Services()
        {
            InitializeComponent();
            
        }
        List<Service> lesServices = new List<Service>();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Cn = new MySqlConnection("server=127.0.0.1;uid=root;password=;database=gesper");

                lesServices = Cn.Query<Service>("SELECT SER_Numero, SER_Designation, SER_Type FROM service;").ToList();

                maj(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void maj()
        {

            if (lesServices == null || lesServices.Count == 0) return;

            Service service = lesServices[postActuel];

            TbxEleAc.Text = (postActuel + 1).ToString();

            TbxNum.Text = service.SER_Numero.ToString();
            TbxDes.Text = service.SER_Designation;
            TbxType.Text = service.SER_Type.ToString();
        }

        private void BtnPE_Click(object sender, RoutedEventArgs e)
        {
            postActuel = 0;
            maj();
        }

        private void BtnP_Click(object sender, RoutedEventArgs e)
        {
            if (postActuel > 0)
            { postActuel--; }
            maj();
        }

        private void BtnSui_Click(object sender, RoutedEventArgs e)
        {
            if (postActuel < lesServices.Count() - 1)
            { postActuel++; }
            maj();
        }

        private void BtnDE_Click(object sender, RoutedEventArgs e)
        {
            postActuel = lesServices.Count() - 1;
            maj();
        }

        private void BtnEnrg_Click(object sender, RoutedEventArgs e)
        {
            int nbligne = Cn.Execute(
            "UPDATE service SET SER_Designation = @designation WHERE SER_Numero = @numero",
            new { designation = TbxDes.Text, numero = lesServices[postActuel].SER_Numero });

            if (nbligne > 0)
            {
                MessageBox.Show("Mise à jour réussie !");

                lesServices = Cn.Query<Service>("SELECT * FROM service;").ToList();
                maj();
            }
            else
            {
                MessageBox.Show("Aucune ligne affectée.");
            }
        }

        private void BtnPlus_Click(object sender, RoutedEventArgs e)
        {
            BtnAjt.IsEnabled = true;

            int maxNumero = Cn.QuerySingle<int>("SELECT MAX(SER_Numero) FROM service");
            TbxNum.Text = (maxNumero + 1).ToString();

            TbxDes.Text = string.Empty;
            TbxType.Text = string.Empty;
        }

        private void BtnAjt_Click(object sender, RoutedEventArgs e)
        {
            int nbligne = Cn.Execute(
            "INSERT INTO service (SER_Numero, SER_Designation, SER_Type) VALUES (@numero, @designation, @type)",
            new { numero = TbxNum.Text, designation = TbxDes.Text, type = TbxType.Text });

            if (nbligne > 0)
            {
                MessageBox.Show("Insertion réussie !");

                lesServices = Cn.Query<Service>("SELECT * FROM service;").ToList();
                postActuel = lesServices.Count - 1;
                maj();

                BtnAjt.IsEnabled = false;
            }
            else
            {
                MessageBox.Show("Aucune ligne insérée.");
            }
            Cn.Close();
        }
    }
}
