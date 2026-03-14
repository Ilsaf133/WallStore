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
using WallStore.DataBase;

namespace WallStore.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var products = DBClass.connect.Product
                .Select(p => new ProductItem
                {
                    Article = p.Article,
                    NameProduct = p.NameProduct,
                    ProductTypeName = p.ProductType.NameTypeProducts,
                    WorkshopName = p.Workshop.NameWorkshop,
                    MinPrice = p.MinPrice
                })
                .OrderBy(p => p.NameProduct)
                .ToList();

            itemsControl.ItemsSource = products;
        }

        private void btnBack_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }

    public class ProductItem
    {
        public string Article { get; set; }
        public string NameProduct { get; set; }
        public string ProductTypeName { get; set; }
        public string WorkshopName { get; set; }
        public decimal? MinPrice { get; set; }
    }
}
