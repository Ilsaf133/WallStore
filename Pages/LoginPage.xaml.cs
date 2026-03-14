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
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void registration_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegistrationPage());
        }

        private void enter_Click(object sender, RoutedEventArgs e)
        {
            if (login.Text == null || password.Password == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка авторизации",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                try
                {
                    var userObj = DBClass.connect.Logins
                        .FirstOrDefault(x => x.Login == login.Text && x.Password == password.Password);
                    if (userObj == null)
                    {
                        MessageBox.Show("Такого пользователя не существует!", "Ошибка входа",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        CurrentUser.User = userObj;
                        NavigationService.Navigate(new NavigationPage());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка" + ex.Message.ToString(), "Уведомление",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}
