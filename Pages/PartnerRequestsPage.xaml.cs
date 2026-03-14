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
    /// Логика взаимодействия для PartnerRequestsPage.xaml
    /// </summary>
    public partial class PartnerRequestsPage : Page
    {
        public PartnerRequestsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var requests = DBClass.connect.RequestPartners
                .Select(r => new RequestItem
                {
                    RequestID = r.RequestID,
                    RequestDate = r.RequestDte,
                    PartnerName = r.Partners.CompanyName,
                    ManagerName = r.Employees.Surname + " " + r.Employees.Name + " " + r.Employees.Patronymic,
                    StatusName = r.Status.NameStatus,
                    TotalAmount = r.TotalAmount
                })
                .OrderByDescending(r => r.RequestDate)
                .ToList();

            itemsControl.ItemsSource = requests;
        }
        private void btnBack_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }

    public class RequestItem
    {
        public int RequestID { get; set; }
        public DateTime? RequestDate { get; set; }
        public string PartnerName { get; set; }
        public string ManagerName { get; set; }
        public string StatusName { get; set; }
        public decimal? TotalAmount { get; set; }
    }
}
