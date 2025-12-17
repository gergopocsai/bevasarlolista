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

namespace bevasarlolista
{
    /// <summary>
    /// Interaction logic for Hozzaadas.xaml
    /// </summary>
    public partial class Hozzaadas : Window
    {
        public ItemModel ujTermek;

        public Hozzaadas()
        {
            InitializeComponent();
        }

        private void closeWindow(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void addProduct(object sender, RoutedEventArgs e)
        {
            int mennyiseg_ = 0;
            int ar_ = 0;

            if (termekNev.Text == "" || !int.TryParse(mennyiseg.Text, out mennyiseg_) || !int.TryParse(egysegAr.Text, out ar_) || tipus.SelectedItem == null)
            {
                MessageBox.Show("Az összes mezőt ki kell tölteni vagy nem megfelelő adatok a beviteli mezőkben!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                ujTermek = new ItemModel(termekNev.Text, int.Parse(mennyiseg.Text), int.Parse(egysegAr.Text), tipus.Text);
                DialogResult = true;
            }
        }
    }
}
