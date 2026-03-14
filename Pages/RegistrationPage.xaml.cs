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
    /// Логика взаимодействия для RegistrationPage.xaml
    /// </summary>
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
            LoadComboxes();
        }

        private void LoadComboxes()
        {
            try
            {
                familyStatusCombo.ItemsSource = DBClass.connect.FamilyStatus.ToList();
                healthCombo.ItemsSource = DBClass.connect.Health.ToList();
                positionCombo.ItemsSource = DBClass.connect.Position.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void registration_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(login.Text) ||
                string.IsNullOrWhiteSpace(password.Password) ||
                string.IsNullOrWhiteSpace(surname.Text) ||
                string.IsNullOrWhiteSpace(name.Text) ||
                birthday.SelectedDate == null ||
                string.IsNullOrWhiteSpace(passportSeries.Text) ||
                string.IsNullOrWhiteSpace(passportNumber.Text) ||
                familyStatusCombo.SelectedItem == null ||
                healthCombo.SelectedItem == null ||
                positionCombo.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка регистрации",
                          MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                if (DBClass.connect.Logins.Count(x => x.Login == login.Text) > 0)
                {
                    MessageBox.Show("Такой пользователь уже сущеаствует", "Ошибка регистрации",
                         MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                try
                {
                    Employees employeesObj = new Employees
                    {
                        Surname = surname.Text.Trim(),
                        Name = name.Text.Trim(),
                        Patronymic = string.IsNullOrWhiteSpace(patronymic.Text) ? null : patronymic.Text.Trim(),
                        Birthday = birthday.SelectedDate.Value,
                        PassportSeries = passportSeries.Text.Trim(),
                        PassportNumber = passportNumber.Text.Trim(),
                        IdStatus = (int)familyStatusCombo.SelectedValue,
                        IdHealth = (int)healthCombo.SelectedValue,
                        IdPosition = (int)positionCombo.SelectedValue
                    };

                    DBClass.connect.Employees.Add(employeesObj);
                    DBClass.connect.SaveChanges();

                    Logins loginsObj = new Logins
                    {
                        Login = login.Text.Trim(),
                        Password = password.Password.Trim(),
                        EmployeeID = employeesObj.EmployeeID
                    };

                    MessageBox.Show("Данные успешно добавлены", "Уведомление",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.Navigate(new LoginPage());
                }
                catch
                {
                    MessageBox.Show("Ошибка при добавлении данных", "Ошибка регистрации",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
