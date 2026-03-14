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
    /// Логика взаимодействия для SuppliersPage.xaml
    /// </summary>
    public partial class SuppliersPage : Page
    {
        public SuppliersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            itemsControl.ItemsSource = DBClass.connect.Suppliers
                .Select(s => new SupplierItem
                {
                    SupplierName = s.SupplierName,
                    INNSupplier = s.INNSupplier,
                    SupplierTypeName = s.TypesOfBissnes.NameType
                })
                .OrderBy(s => s.SupplierName)
                .ToList();
        }

        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e) { }
        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void btnAdd_Click(object sender, System.Windows.RoutedEventArgs e) { }
        private void btnBack_Click(object sender, System.Windows.RoutedEventArgs e) => NavigationService.GoBack();
    }

    public class SupplierItem
    {
        public string SupplierName { get; set; }
        public string INNSupplier { get; set; }
        public string SupplierTypeName { get; set; }
    }
}
