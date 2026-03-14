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
    /// Логика взаимодействия для PartnerSalesHistoryPage.xaml
    /// </summary>
    public partial class PartnerSalesHistoryPage : Page
    {
        public PartnerSalesHistoryPage()
        {
            InitializeComponent();
            LoadSales();
        }

        private void LoadSales()
        {
            var sales = from psh in DBClass.connect.PartnerSalesHistory
                        join rp in DBClass.connect.RequestPartners on psh.RequestID equals rp.RequestID
                        join rd in DBClass.connect.RequestDetails on rp.RequestID equals rd.RequestID
                        join prod in DBClass.connect.Product on rd.ProductID equals prod.ProductID
                        join partner in DBClass.connect.Partners on rp.PartnerID equals partner.PartnerID
                        orderby psh.SaleDate descending
                        select new SaleItem
                        {
                            PartnerName = partner.CompanyName,
                            ProductName = prod.NameProduct,
                            Quantity = (int)rd.Quantity,
                            SaleDate = psh.SaleDate
                        };

            dgSales.ItemsSource = sales.ToList();
        }

        private void btnBack_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }

    public class SaleItem
    {
        public string PartnerName { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public DateTime? SaleDate { get; set; }
    }
}

