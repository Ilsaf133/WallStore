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
using System.Windows.Shapes;
using WallStore.DataBase;

namespace WallStore.Windows
{
    /// <summary>
    /// Логика взаимодействия для PartnerEditWindow.xaml
    /// </summary>
    public partial class PartnerEditWindow : Window
    {
        private Partners _currentPartner;
        private bool _isEditMode;

        public PartnerEditWindow(Partners partner = null)
        {
            InitializeComponent();
            LoadTypes();

            _currentPartner = partner;
            _isEditMode = partner != null;

            if (_isEditMode)
            {
                windowTitle.Text = "Редактирование партнера";
                LoadPartnerData();
            }
            else
            {
                windowTitle.Text = "Добавление партнера";
                discountSection.Visibility = Visibility.Collapsed;
                _currentPartner = new Partners();
            }
        }

        private void LoadTypes()
        {
            try
            {
                typeComboBox.ItemsSource = DBClass.connect.TypesOfBissnes.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPartnerData()
        {
            if (_currentPartner == null) return;

            typeComboBox.SelectedValue = _currentPartner.TypeId;
            companyNameTextBox.Text = _currentPartner.CompanyName;
            addressTextBox.Text = _currentPartner.UrAdress;
            innTextBox.Text = _currentPartner.INN;
            directorTextBox.Text = _currentPartner.DirectorFullName;
            phoneTextBox.Text = _currentPartner.Phone;
            emailTextBox.Text = _currentPartner.Email;
            ratingTextBox.Text = _currentPartner.Raiting?.ToString();

            var discount = _currentPartner.PartnerDiscount
                .OrderByDescending(d => d.CalculationDate)
                .FirstOrDefault();

            if (discount != null)
            {
                currentDiscountText.Text = $"{discount.CurrentDiscount}%";
                salesVolumeTextBox.Text = discount.TotalSalesVolume?.ToString();
            }
            else
            {
                currentDiscountText.Text = "0%";
                salesVolumeTextBox.Text = "0";
            }
            CalculateDiscount();
        }

        private void CalculateDiscount()
        {
            if (decimal.TryParse(salesVolumeTextBox.Text, out decimal salesVolume))
            {
                decimal discount = 0;
                if (salesVolume > 300000) discount = 10;
                else if (salesVolume > 200000) discount = 7;
                else if (salesVolume > 100000) discount = 5;
                else if (salesVolume > 50000) discount = 3;

                currentDiscountText.Text = $"{discount}%";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (typeComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(companyNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(addressTextBox.Text) ||
                string.IsNullOrWhiteSpace(innTextBox.Text) ||
                string.IsNullOrWhiteSpace(directorTextBox.Text) ||
                string.IsNullOrWhiteSpace(phoneTextBox.Text) ||
                string.IsNullOrWhiteSpace(emailTextBox.Text) ||
                string.IsNullOrWhiteSpace(ratingTextBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(ratingTextBox.Text, out decimal rating) || rating < 0 || rating > 5)
            {
                MessageBox.Show("Рейтинг должен быть числом от 0 до 5!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                _currentPartner.TypeId = (int)typeComboBox.SelectedValue;
                _currentPartner.CompanyName = companyNameTextBox.Text.Trim();
                _currentPartner.UrAdress = addressTextBox.Text.Trim();
                _currentPartner.INN = innTextBox.Text.Trim();
                _currentPartner.DirectorFullName = directorTextBox.Text.Trim();
                _currentPartner.Phone = phoneTextBox.Text.Trim();
                _currentPartner.Email = emailTextBox.Text.Trim();
                _currentPartner.Raiting = rating;

                if (!_isEditMode)
                {
                    DBClass.connect.Partners.Add(_currentPartner);
                }

                DBClass.connect.SaveChanges();

                if (_isEditMode && !string.IsNullOrWhiteSpace(salesVolumeTextBox.Text))
                {
                    if (decimal.TryParse(salesVolumeTextBox.Text, out decimal salesVolume))
                    {
                        decimal discount = 0;
                        if (salesVolume > 300000) discount = 10;
                        else if (salesVolume > 200000) discount = 7;
                        else if (salesVolume > 100000) discount = 5;
                        else if (salesVolume > 50000) discount = 3;

                        var partnerDiscount = new PartnerDiscount
                        {
                            PartnerID = _currentPartner.PartnerID,
                            TotalSalesVolume = salesVolume,
                            CurrentDiscount = discount,
                            CalculationDate = DateTime.Now
                        };

                        DBClass.connect.PartnerDiscount.Add(partnerDiscount);
                        DBClass.connect.SaveChanges();
                    }
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
