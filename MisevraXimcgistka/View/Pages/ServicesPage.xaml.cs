using MisevraXimcgistka.Model;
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

namespace MisevraXimcgistka.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для ServicesPage.xaml
    /// </summary>
    public partial class ServicesPage : Page
    {
        private MisevraXimchistka2Entities db;
        private services_ selectedService;
        public ServicesPage()
        {
            InitializeComponent();
            db = new MisevraXimchistka2Entities();
            LoadData();
        }
        private void LoadData()
        {
            ServicesDataGrid.ItemsSource = db.services_.ToList();
        }
        private void ServicesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedService = ServicesDataGrid.SelectedItem as services_;
            if (selectedService != null)
            {
                NameTextBox.Text = selectedService.name_;
                PriceTextBox.Text = selectedService.price.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NameTextBox.Text))
            {
                MessageBox.Show("Введите название услуги");
                return;
            }

            int price = 0;
            int.TryParse(PriceTextBox.Text, out price);

            var service = new services_
            {
                id = db.services_.Any() ? db.services_.Max(s => s.id) + 1 : 1,
                name_ = NameTextBox.Text,
                price = price
            };

            db.services_.Add(service);
            db.SaveChanges();
            LoadData();
            ClearFields();
            MessageBox.Show("Услуга добавлена");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (selectedService == null)
            {
                MessageBox.Show("Выберите услугу для редактирования");
                return;
            }

            int price = 0;
            int.TryParse(PriceTextBox.Text, out price);

            selectedService.name_ = NameTextBox.Text;
            selectedService.price = price;

            db.SaveChanges();
            LoadData();
            ClearFields();
            MessageBox.Show("Услуга обновлена");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (selectedService == null)
            {
                MessageBox.Show("Выберите услугу для удаления");
                return;
            }

            if (MessageBox.Show("Удалить услугу?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.services_.Remove(selectedService);
                db.SaveChanges();
                LoadData();
                ClearFields();
                MessageBox.Show("Услуга удалена");
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        private void ClearFields()
        {
            NameTextBox.Text = "";
            PriceTextBox.Text = "";
            selectedService = null;
        }
    }
}
