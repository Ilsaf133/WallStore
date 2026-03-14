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
    /// Логика взаимодействия для MaterialsPage.xaml
    /// </summary>
    public partial class MaterialsPage : Page
    {
        public MaterialsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var materials = DBClass.connect.Materials
                .Select(m => new MaterialItem
                {
                    NameMaterial = m.NameMaterial,
                    UnitName = m.UnitOfMeasure.NameUnit,
                    PricePerUnit = m.PricePerUnit,
                    StockQuantity = m.StockQuantuty
                })
                .OrderBy(m => m.NameMaterial)
                .ToList();

            itemsControl.ItemsSource = materials;
        }
        private void btnBack_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }

    public class MaterialItem
    {
        public string NameMaterial { get; set; }
        public string MaterialTypeName { get; set; }
        public string UnitName { get; set; }
        public decimal? PricePerUnit { get; set; }
        public decimal? StockQuantity { get; set; }
    }
}
