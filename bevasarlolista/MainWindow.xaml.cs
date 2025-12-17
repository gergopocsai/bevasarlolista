using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace bevasarlolista
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    public class ItemModel
    {
        public string Termek {  get; set; }
        public int Mennyiseg {  get; set; }
        public int Egysegar {  get; set; }
        public string Tipus {  get; set; }
        public int Osszesen {  get; set; }

        public ItemModel(string termek, int mennyiseg, int egysegar, string tipus)
        {
            Termek = termek;
            Mennyiseg = mennyiseg;
            Egysegar = egysegar;
            Tipus = tipus;
            Osszesen = mennyiseg*egysegar;
        }
    }

    public partial class MainWindow : Window
    {
        List<ItemModel> termekek = new List<ItemModel>();
        public MainWindow()
        {            
            InitializeComponent();
            termekek.Add(new ItemModel("Tej", 5, 450, "A"));
            termekek.Add(new ItemModel("Kenyer", 10, 350, "B"));
            termekek.Add(new ItemModel("Sajt", 2, 1200, "A"));
            termekek.Add(new ItemModel("Alma", 20, 200, "C"));
            termekek.Add(new ItemModel("Narancs", 15, 300, "C"));
            termekek.Add(new ItemModel("Hús", 3, 2500, "D"));
            termekek.Add(new ItemModel("Csokoládé", 7, 900, "B"));
            termekek.Add(new ItemModel("Kenyér", 1, 450, "B"));
            termekek.Add(new ItemModel("Tej", 12, 400, "A"));
            termekek.Add(new ItemModel("Sajt", 5, 1500, "D"));
            dataGrid.ItemsSource = termekek;
            priceProgressBar.Minimum = termekek.Min(x => x.Egysegar);
            priceProgressBar.Maximum = termekek.Max(x => x.Egysegar);
        }

        private void openAdd(object sender, RoutedEventArgs e)
        {
            var ujtermek = new Hozzaadas();
            if (ujtermek.ShowDialog() == true)
            {
                termekek.Add(ujtermek.ujTermek);
                dataGrid.ItemsSource =termekek;
                dataGrid.Items.Refresh();
            }
        }

        private void delete(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem != null && dataGrid.SelectedItem is ItemModel)
            {
                termekek.Remove((ItemModel)dataGrid.SelectedItem);
                dataGrid.ItemsSource = termekek;
                dataGrid.Items.Refresh();
            }
        }

        private void Aexpensives(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Tipus == "A").OrderByDescending(t => t.Osszesen).Take(3);
        }

        private void top5Price(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.OrderByDescending(t => t.Osszesen).Take(5);
        }

        private void amountMoreThan1(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Mennyiseg > 1).Select(x=>new { Nev = x.Termek, Mennyiseg = x.Mennyiseg});
        }

        private void loadDatas(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek;
        }

        private void descendingByPrice(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.OrderByDescending(t => t.Egysegar);
        }

        private void dTypeBiggerThan500(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Tipus == "D" && t.Osszesen > 500);
        }

        private void namePriceABC(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.OrderBy(t => t.Termek).Select(x => new { Nev = x.Termek, Ar = x.Osszesen });        
        }

        private void tpyedbPrice(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.GroupBy(t => t.Tipus).Select(x => new { Tipus = x.Key, Darab = x.Count(), Osszertek = x.Sum(y=>y.Osszesen) });
        }

        private void typeAVG(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.GroupBy(t => t.Tipus).Select(x => new { Tipus = x.Key, Atlagar = (int)(x.Average(y=>y.Osszesen)) });
        }

        private void biggestPriceByCategory(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.GroupBy(t => t.Tipus).Select(x => new { Tipus = x.Key, Osszar = 
                x.Max(y=>y.Osszesen)});
        }

        private void BClessT1000(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Tipus == "B" || t.Tipus == "C").Where(t => t.Osszesen < 1000);
        }

        private void bigger500andST(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Tipus == "D" && t.Egysegar > 500).Select(x => new { Termek = x.Termek, Egysegar = x.Egysegar, Tipus = x.Tipus });
        }

        private void amountMT10PriceLT1000(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Mennyiseg > 10 && t.Egysegar < 1000);
        }

        private void PriceBT2000ABC(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Osszesen > 2000).OrderBy(t=>t.Termek);
        }

        private void nameType(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Select(x => new { Termek = x.Termek, Tipus = x.Tipus });
        }

        private void highestPriceByType(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.GroupBy(t => t.Tipus).Select(x => x.OrderByDescending(item => item.Egysegar).First()).Select(item => new { item.Termek, item.Tipus, item.Egysegar });
        }

        private void sumAmountByType(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.GroupBy(t => t.Tipus).Select(x => new { Kategoria = x.Key, Darab = x.Count() });
        }

        private void isProductWithPrice0(object sender, RoutedEventArgs e)
        {

            dataGrid.ItemsSource = termekek.Where(t => t.Egysegar == 0);
            if(dataGrid.Items.Count == 0)
            {
                MessageBox.Show("Nincs 0 Ft-os termék.","Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void onlyBreads(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(x=>x.Termek == "Kenyer");
        }

        private void egyezoAr(object sender, RoutedEventArgs e)
        {
            var egyformak = termekek.GroupBy(x => x.Egysegar).Select(g => new{darab=  g.Count()}).Any(z=>z.darab>1);

            if(egyformak == true)
            {
                MessageBox.Show("Vannak olyan termékek, amelyekből több van.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Nincsenek olyan termékek, amelyekből több van.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void Valtozas(object sender, TextChangedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Termek.ToLower().Contains(textBox.Text.ToLower())).ToList();
        }

        private void egyezo(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek
                .GroupBy(t => t.Termek)
                .Where(t => t.Count() > 1)
                .SelectMany(t => t);
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedItem is ItemModel selectedItem)
            {

                priceProgressBar.Value = selectedItem.Egysegar;
            }
        }

        private void nemc(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.Where(t => t.Tipus != "C");
        }

        private void nevHosszSzerint(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek.OrderBy(x => x.Termek.Length);
        }

        private void aTipusOsszAr(object sender, RoutedEventArgs e)
        {
            dataGrid.ItemsSource = termekek
                .Where(t => t.Tipus == "A")
                .OrderBy(t => t.Termek)
                .Select(t => new
                {
                    Kategória = t.Tipus,
                    Név = t.Termek,
                    Összes = t.Osszesen
                });
        }
    }
}