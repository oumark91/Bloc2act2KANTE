using Dapper;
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

namespace Bloc2act2KANTE
{
    /// <summary>
    /// Logique d'interaction pour SalariesParService.xaml
    /// </summary>
    public partial class SalariesParService : Window
    {
        MySqlConnection Cn;
        public SalariesParService()
        {
            InitializeComponent();
        }
        public static List<Salarie> LesSalaries;
        private void Window_Activated(object sender, EventArgs e)
        {
           
        }

        private void CmbSer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {


            try
            {
                Cn = new MySqlConnection("server=127.0.0.1;uid=root;password=;database=gesper");

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
            DgSPSer.ItemsSource = Cn.Query<Salarie>("SELECT * FROM salarie WHERE SER_Numero = " + (CmbSer.SelectedIndex+1) + ";");
            DgSPSer.Columns[0].Header = "numéro salarié";
            DgSPSer.Columns[1].Header = "nom salarié";
            DgSPSer.Columns[2].Header = "prénom salarié";
            DgSPSer.Columns[3].Header = "Cadre";
            DgSPSer.Columns[4].Header = "salaire";
            DgSPSer.Columns[5].Header = "service";
            
            DgSPSer.SelectedIndex = 0;

            int res = Cn.QuerySingle<int>("SELECT count(*)FROM salarie WHERE SER_Numero =" + (CmbSer.SelectedIndex + 1) + ";");
            lblNbS.Content = "le nombre de salarié est de : " + res;
            Cn.Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                
                Cn = new MySqlConnection("server=127.0.0.1;uid=root;database=gesper");
                LesSalaries = Cn.Query<Salarie>("SELECT SER_Numero FROM service;").ToList();
                
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
                CmbSer.Items.Clear();
            }
            
            foreach (Salarie UnSalarie in LesSalaries)
            {
                
                CmbSer.Items.Add(UnSalarie.SER_Numero);
            }
        }
    }
}
