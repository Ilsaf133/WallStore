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
using WallStore.Windows;


namespace WallStore.Pages
{
    /// <summary>
    /// Логика взаимодействия для PartnerListPage.xaml
    /// </summary>
    public partial class PartnerListPage : Page
    {
        private List<Partners> _allPartners;
        private bool _isAdmin;

        public PartnerListPage()
        {
            InitializeComponent();

            _isAdmin = CurrentUser.User?.Employees?.IdPosition == 1;

            if (_isAdmin)
            {
                btnAdd.Visibility = Visibility.Visible;
            }

            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                _allPartners = DBClass.connect.Partners
                    .Include("TypesOfBissnes")
                    .Include("PartnerDiscount")
                    .ToList();

                partnersItemsControl.ItemsSource = _allPartners;

                if (_isAdmin)
                {
                    ShowAdminButtons();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowAdminButtons()
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                foreach (var item in partnersItemsControl.Items)
                {
                    var container = partnersItemsControl.ItemContainerGenerator.ContainerFromItem(item) as ContentPresenter;
                    if (container != null)
                    {
                        var editButton = FindChild<Button>(container, "btnEdit");
                        var deleteButton = FindChild<Button>(container, "btnDelete");

                        if (editButton != null) editButton.Visibility = Visibility.Visible;
                        if (deleteButton != null) deleteButton.Visibility = Visibility.Visible;
                    }
                }
            }), System.Windows.Threading.DispatcherPriority.Loaded);
        }

        private T FindChild<T>(DependencyObject parent, string childName) where T : FrameworkElement
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);

                if (child is T && ((T)child).Name == childName)
                    return (T)child;

                var result = FindChild<T>(child, childName);
                if (result != null)
                    return result;
            }
            return null;
        }

        private void FilterPartners()
        {
            if (_allPartners == null) return;

            string searchText = searchTextBox.Text?.ToLower() ?? "";
            var filteredList = _allPartners.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredList = filteredList.Where(p =>
                    (p.CompanyName != null && p.CompanyName.ToLower().Contains(searchText)) ||
                    (p.DirectorFullName != null && p.DirectorFullName.ToLower().Contains(searchText)) ||
                    (p.Phone != null && p.Phone.Contains(searchText)) ||
                    (p.Email != null && p.Email.ToLower().Contains(searchText)) ||
                    (p.TypesOfBissnes?.NameType != null && p.TypesOfBissnes.NameType.ToLower().Contains(searchText))
                );
            }

            if (sortComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string sortBy = selectedItem.Tag.ToString();
                switch (sortBy)
                {
                    case "CompanyName":
                        filteredList = filteredList.OrderBy(p => p.CompanyName);
                        break;
                    case "Raiting":
                        filteredList = filteredList.OrderByDescending(p => p.Raiting);
                        break;
                    case "TypeName":
                        filteredList = filteredList.OrderBy(p => p.TypesOfBissnes?.NameType);
                        break;
                }
            }

            partnersItemsControl.ItemsSource = filteredList.ToList();

            if (_isAdmin)
            {
                ShowAdminButtons();
            }
        }

        private void searchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterPartners();
        }

        private void sortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterPartners();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new PartnerEditWindow(null);
            editWindow.ShowDialog();
            LoadPartners();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int partnerId)
            {
                var partner = _allPartners.FirstOrDefault(p => p.PartnerID == partnerId);
                if (partner != null)
                {
                    var editWindow = new PartnerEditWindow(partner);
                    editWindow.ShowDialog();
                    LoadPartners();
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int partnerId)
            {
                var result = MessageBox.Show("Вы действительно хотите удалить этого партнера?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var partner = DBClass.connect.Partners
                            .FirstOrDefault(p => p.PartnerID == partnerId);

                        if (partner != null)
                        {
                            var discounts = DBClass.connect.PartnerDiscount
                                .Where(d => d.PartnerID == partnerId).ToList();

                            foreach (var discount in discounts)
                            {
                                DBClass.connect.PartnerDiscount.Remove(discount);
                            }

                            DBClass.connect.Partners.Remove(partner);
                            DBClass.connect.SaveChanges();

                            LoadPartners();
                            MessageBox.Show("Партнер успешно удален", "Успех",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (_isAdmin)
            {
                btnAdd.Visibility = Visibility.Visible;
                ShowAdminButtons();
            }
        }
    }
}
