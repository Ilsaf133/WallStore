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
    /// Логика взаимодействия для NavigationPage.xaml
    /// </summary>
    public partial class NavigationPage : Page
    {
        public Logins _curUs;
        public NavigationPage()
        {
            InitializeComponent();

            _curUs = CurrentUser.User;
            if (_curUs != null && _curUs.EmployeeID.HasValue)
            {
                _curUs = DBClass.connect.Logins.Include("Employees")
                    .Include("Employees.Position")
                    .FirstOrDefault(x => x.LoginID == _curUs.LoginID);

                CurrentUser.User = _curUs;
            }

            UpdateButtonVisability();

        }

        private void UpdateButtonVisability()
        {
            btnEmployees.Visibility = Visibility.Collapsed;
            btnPartnerRequests.Visibility = Visibility.Collapsed;

            try
            {
                if (_curUs.Employees.IdPosition.HasValue)
                {
                    int positionId = _curUs.Employees.IdPosition.Value;

                    if (positionId == 1)
                    {
                        btnEmployees.Visibility = Visibility.Visible;
                    }
                    if (positionId == 4)
                    {
                        btnPartnerRequests.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnPartners_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PartnerListPage());
        }

        private void btnSuppliers_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SuppliersPage());
        }

        private void btnProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void btnMaterials_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MaterialsPage());
        }

        private void btnEmployees_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeesPage());
        }

        private void btnPartnerRequests_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PartnerRequestsPage());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти из системы?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                CurrentUser.User = null;
                NavigationService.Navigate(new LoginPage());
            }
        }

        private void btnViewHistory_Click(object sender, RoutedEventArgs e)
        {
                NavigationService.Navigate(new PartnerSalesHistoryPage());
        }
    }
}
