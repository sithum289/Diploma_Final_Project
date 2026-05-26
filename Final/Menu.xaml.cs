using System.Windows;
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

namespace Final
{
    public partial class MenuPage : Window
    {
        public MenuPage()
        {
            InitializeComponent();
        }

        

        private void BtnStock_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mnw = new MainWindow();
            this.Close();
            mnw.Show();
        }

        private void BtnDebtors_Click(object sender, RoutedEventArgs e)
        {
            Debtors debtors = new Debtors();
            this.Close();
            debtors.Show();
           
        }

        private void BtnInvoice_Click(object sender, RoutedEventArgs e)
        {
            Billing billing = new Billing();   
            this.Close();
            billing.Show();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            this.Close();
            login.Show();
        }
    }
}
