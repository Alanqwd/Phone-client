using Phone_client;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Client
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Phone> Phones { get; set; }
        public ObservableCollection<Company> Companies { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var phones = await ServerControl.GetPhones();
                Phones = new ObservableCollection<Phone>(phones);
                mainDataGridView.ItemsSource = Phones;
                Console.WriteLine($"Загружено {phones.Count} телефонов");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка: {ex.Message}\n\n{ex.InnerException?.Message}",
                    "Подключение",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {

                Phones = new ObservableCollection<Phone>();
                Companies = new ObservableCollection<Company>();


                Companies.Add(new Company { Id = 1, Title = "Apple", CEO = "Tim Cook", Capital = 1000 });
                Companies.Add(new Company { Id = 2, Title = "Samsung", CEO = "Kim", Capital = 2000 });

                Phones.Add(new Phone { Id = 1, Title = "iPhone 13", Price = 799, CompanyId = 1, CompanyEntity = Companies[0] });
                Phones.Add(new Phone { Id = 2, Title = "Galaxy S22", Price = 899, CompanyId = 2, CompanyEntity = Companies[1] });
         

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
          
            if (sender is Button button && button.DataContext is Phone selectedPhone)
            {
              
               
                 var window1 = new Window1(); 
                 window1.ShowDialog();

                if (window1.ShowDialog() == true)
                {
        
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Phone phoneToDelete)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить '{phoneToDelete.Title}'?",
                                             "Подтверждение",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                
                        Phones.Remove(phoneToDelete);

                        MessageBox.Show("Запись удалена.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                    }
                }
            }
        }
    }
}