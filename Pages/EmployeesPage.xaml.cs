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
    /// Логика взаимодействия для EmployeesPage.xaml
    /// </summary>
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var employees = DBClass.connect.Employees
                .Select(e => new EmployeeItem
                {
                    FullName = e.Surname + " " + e.Name + " " + e.Patronymic,
                    PositionName = e.Position.NamePosition,
                    Birthday = e.Birthday,
                    Passport = e.PassportSeries + " " + e.PassportNumber
                })
                .OrderBy(e => e.FullName)
                .ToList();

            itemsControl.ItemsSource = employees;
        }

        private void btnBack_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }

    public class EmployeeItem
    {
        public string FullName { get; set; }
        public string PositionName { get; set; }
        public DateTime? Birthday { get; set; }
        public string Passport { get; set; }
    }
}
