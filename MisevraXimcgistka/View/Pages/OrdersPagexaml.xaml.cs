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
    /// Логика взаимодействия для OrdersPagexaml.xaml
    /// </summary>
    public partial class OrdersPagexaml : Page
    {
        private MisevraXimchistka2Entities db;
        private orders selectedOrder;
        public OrdersPagexaml()
        {
            InitializeComponent();
            db = new MisevraXimchistka2Entities();
            LoadData();
            LoadCombos();
        }
        private void LoadData()
        {
            OrdersDataGrid.ItemsSource = db.orders.ToList();
        }
        private void LoadCombos()
        {
            CustomerComboBox.ItemsSource = db.customers.ToList();
            ServiceComboBox.ItemsSource = db.services_.ToList();
            OrderDatePicker.SelectedDate = DateTime.Today;
        }
        private void OrdersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedOrder = OrdersDataGrid.SelectedItem as orders;
            if (selectedOrder != null)
            {
                CustomerComboBox.SelectedValue = selectedOrder.customer_id;
                ServiceComboBox.SelectedValue = selectedOrder.service_id;
                OrderDatePicker.SelectedDate = selectedOrder.order_date;
                StatusTextBox.Text = selectedOrder.status_;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerComboBox.SelectedValue == null || ServiceComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента и услугу");
                return;
            }

            var order = new orders
            {
                id = db.orders.Any() ? db.orders.Max(o => o.id) + 1 : 1,
                customer_id = (int)CustomerComboBox.SelectedValue,
                service_id = (int)ServiceComboBox.SelectedValue,
                order_date = OrderDatePicker.SelectedDate,
                status_ = StatusTextBox.Text
            };

            db.orders.Add(order);
            db.SaveChanges();
            LoadData();
            ClearFields();
            MessageBox.Show("Заказ добавлен");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для редактирования");
                return;
            }

            selectedOrder.customer_id = (int)CustomerComboBox.SelectedValue;
            selectedOrder.service_id = (int)ServiceComboBox.SelectedValue;
            selectedOrder.order_date = OrderDatePicker.SelectedDate;
            selectedOrder.status_ = StatusTextBox.Text;

            db.SaveChanges();
            LoadData();
            ClearFields();
            MessageBox.Show("Заказ обновлен");
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для удаления");
                return;
            }

            if (MessageBox.Show("Удалить заказ?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.orders.Remove(selectedOrder);
                db.SaveChanges();
                LoadData();
                ClearFields();
                MessageBox.Show("Заказ удален");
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
            CustomerComboBox.SelectedIndex = -1;
            ServiceComboBox.SelectedIndex = -1;
            OrderDatePicker.SelectedDate = DateTime.Today;
            StatusTextBox.Text = "";
            selectedOrder = null;
        }
    }
}
