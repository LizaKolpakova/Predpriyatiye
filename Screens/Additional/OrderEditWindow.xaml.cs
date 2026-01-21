using EnterpriceManagement.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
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

namespace EnterpriceManagement.Screens.Additional
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private ProductionOrder _order;
        private EnterpriceModel _context;
        private bool _isNew;

        public OrderEditWindow(ProductionOrder order, EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            if (order == null)
            {
                _order = new ProductionOrder
                {
                    Status = "в ожидании",
                    StartDate = DateTime.Today
                };
                _isNew = true;
            }
            else
            {
                _order = order;
                txtClient.Text = order.Client;
                dpStart.SelectedDate = order.StartDate;
                dpEnd.SelectedDate = order.EndDate;
                txtQuantity.Text = order.Cost?.ToString(CultureInfo.InvariantCulture) ?? "";
            }

            LoadProducts();
            if (!_isNew)
            {
                cbProducts.SelectedValue = order.ProductId;
            }
        }

        private void LoadProducts()
        {
            _context.Product.Load();
            cbProducts.ItemsSource = _context.Product.Local;
            cbProducts.DisplayMemberPath = "Name";
            cbProducts.SelectedValuePath = "Id";
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClient.Text))
            {
                MessageBox.Show("Укажите клиента.");
                return;
            }

            if (cbProducts.SelectedItem == null)
            {
                MessageBox.Show("Выберите продукцию.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть целым положительным числом.");
                return;
            }

            if (!dpStart.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите дату начала.");
                return;
            }

            _order.Client = txtClient.Text.Trim();
            _order.ProductId = (int)cbProducts.SelectedValue;
            _order.Cost = quantity;
            _order.StartDate = dpStart.SelectedDate.Value;
            _order.EndDate = dpEnd.SelectedDate;

            if (_isNew)
                _context.ProductionOrder.Add(_order);

            try
            {
                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void OnCancel(object sender, RoutedEventArgs e) => Close();
    }
}
