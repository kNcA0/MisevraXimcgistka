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
    /// Логика взаимодействия для CustomersPage.xaml
    /// </summary>
    public partial class CustomersPage : Page
    {
        private MisevraXimchistka2Entities db;
        private customers selectedCustomer;
        public CustomersPage()
        {
            InitializeComponent();
            db = new MisevraXimchistka2Entities();
            LoadData();
        }

        private void LoadData()
        {
            throw new NotImplementedException();
        }

        private void CustomersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedCustomer = CustomersDataGrid.SelectedItem as customers;
            if (selectedCustomer != null)
            {
                NameTextBox.Text = selectedCustomer.name_;
                PhoneTextBox.Text = selectedCustomer.phone;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NameTextBox.Text))
            {
                MessageBox.Show("Введите имя клиента");
                return;
            }

            var customer = new customers
            {
                id = db.customers.Any() ? db.customers.Max(c => c.id) + 1 : 1,
                name_ = NameTextBox.Text,
                phone = PhoneTextBox.Text
            };

            db.customers.Add(customer);
            db.SaveChanges();
            LoadData();
            ClearFields();
            MessageBox.Show("Клиент добавлен");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Выберите клиента для редактирования");
                return;
            }

            selectedCustomer.name_ = NameTextBox.Text;
            selectedCustomer.phone = PhoneTextBox.Text;

            db.SaveChanges();
            LoadData();
            ClearFields();
            MessageBox.Show("Данные обновлены");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (selectedCustomer == null)
            {
                MessageBox.Show("Выберите клиента для удаления");
                return;
            }

            if (MessageBox.Show("Удалить клиента?", "Подтверждение", 
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.customers.Remove(selectedCustomer);
                db.SaveChanges();
                LoadData();
                ClearFields();
                MessageBox.Show("Клиент удален");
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
            PhoneTextBox.Text = "";
            selectedCustomer = null;
        }
    }
}
