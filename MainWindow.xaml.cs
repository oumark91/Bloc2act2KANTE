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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bloc2act2KANTE
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static List<Salarie> LesSalaries = new List<Salarie>();
        

        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MListeSalaries_Click(object sender, RoutedEventArgs e)
        {
            Salaries salaries = new Salaries();
            salaries.Show();
        }

        private void MListeSalaries1_Click(object sender, RoutedEventArgs e)
        {
            SalaireService1 service = new SalaireService1();
            service.Show();
        }

        private void MlistePS_Click(object sender, RoutedEventArgs e)
        {
            SalariesParService salaire = new SalariesParService();
            salaire.Show();
        }

        private void MListeServices_Click(object sender, RoutedEventArgs e)
        {
            Services services = new Services();
            services.Show();
        }

        private void MlisteEnfant_Click(object sender, RoutedEventArgs e)
        {
            Enfants enfants = new Enfants();
            enfants.Show();
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
