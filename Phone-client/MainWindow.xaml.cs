using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Client
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Phone> _phones;
        private ObservableCollection<Company> _companies;
        private Phone _selectedPhone;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var phonesList = await ServerControl.GetPhones();
                _phones = new ObservableCollection<Phone>(phonesList);
                PhoneListBox.ItemsSource = _phones;

                var companiesList = await ServerControl.GetCompanies();
                _companies = new ObservableCollection<Company>(companiesList);
                CompanyComboBox.ItemsSource = _companies;
                CompanyComboBox.DisplayMemberPath = "Title";
                CompanyComboBox.SelectedValuePath = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        // === Выбор телефона из списка ===
        private void PhoneListBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (PhoneListBox.SelectedItem is Phone phone)
            {
                _selectedPhone = phone;

                TxtModel.Text = phone.Title;
                TxtPrice.Text = phone.Price.ToString("F2");
                CompanyComboBox.SelectedValue = phone.CompanyId;

                BtnDelete.Visibility = Visibility.Visible;
            }
        }

        // === Кнопка "Отмена" ===
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            TxtModel.Text = string.Empty;
            TxtPrice.Text = string.Empty;
            CompanyComboBox.SelectedIndex = -1;
            _selectedPhone = null;
            BtnDelete.Visibility = Visibility.Collapsed;
            PhoneListBox.SelectedItem = null;
        }

        // === Кнопка "Сохранить" ===
        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtModel.Text) ||
                string.IsNullOrWhiteSpace(TxtPrice.Text) ||
                CompanyComboBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все поля", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TxtPrice.Text, out decimal price))
            {
                MessageBox.Show("Неверный формат цены", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int companyId = Convert.ToInt32(CompanyComboBox.SelectedValue);
            string title = TxtModel.Text.Trim();

            try
            {
                if (_selectedPhone != null)
                {
                    // === РЕДАКТИРОВАНИЕ ===
                    _selectedPhone.Title = title;
                    _selectedPhone.CompanyId = companyId;
                    _selectedPhone.Price = price;

                    bool success = await ServerControl.UpdatePhone(_selectedPhone);

                    if (success)
                    {
                        // Обновляем элемент в коллекции для отображения изменений
                        int index = _phones.IndexOf(_selectedPhone);
                        if (index >= 0)
                        {
                            _phones[index] = new Phone
                            {
                                Id = _selectedPhone.Id,
                                Title = _selectedPhone.Title,
                                CompanyId = _selectedPhone.CompanyId,
                                Price = _selectedPhone.Price,
                                CompanyEntity = _selectedPhone.CompanyEntity
                            };
                        }
                        MessageBox.Show("Телефон обновлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при обновлении", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // === ДОБАВЛЕНИЕ ===
                    var newPhone = new Phone
                    {
                        Title = title,
                        CompanyId = companyId,
                        Price = price
                    };

                    bool success = await ServerControl.AddPhone(newPhone);

                    if (success)
                    {
                        // Перезагружаем список, чтобы получить новый ID от сервера
                        await LoadDataAsync();
                        ClearFields();
                        MessageBox.Show("Телефон добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при добавлении", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // === Кнопка "Удалить" ===
        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPhone == null) return;

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить телефон \"{_selectedPhone.Title}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    bool success = await ServerControl.DeletePhone(_selectedPhone);

                    if (success)
                    {
                        _phones.Remove(_selectedPhone);
                        ClearFields();
                        MessageBox.Show("Телефон удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}