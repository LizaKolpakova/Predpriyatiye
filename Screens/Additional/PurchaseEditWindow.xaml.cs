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
    /// Логика взаимодействия для PurchaseEditWindow.xaml
    /// </summary>
    public partial class PurchaseEditWindow : Window
    {
        private Purchase _purchase;
        private EnterpriceModel _context;
        private bool _isNew;

        public PurchaseEditWindow(Purchase purchase, EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            if (purchase == null)
            {
                _purchase = new Purchase { Date = DateTime.Today };
                _isNew = true;
            }
            else
            {
                _purchase = purchase;
                dpDate.SelectedDate = purchase.Date;
            }

            LoadSuppliers();
            LoadMaterials();

            if (!_isNew)
            {
                cbSuppliers.SelectedValue = purchase.SupplierId;
                cbMaterials.SelectedValue = purchase.MaterialId;
                txtCost.Text = purchase.Cost?.ToString(CultureInfo.InvariantCulture) ?? "";
                txtPrice.Text = purchase.Price?.ToString(CultureInfo.InvariantCulture) ?? "";
            }
        }

        private void LoadSuppliers()
        {
            _context.Supplier.Load();
            cbSuppliers.ItemsSource = _context.Supplier.Local;
            cbSuppliers.DisplayMemberPath = "Name";
            cbSuppliers.SelectedValuePath = "Id";
        }

        private void LoadMaterials()
        {
            _context.Material.Load();
            cbMaterials.ItemsSource = _context.Material.Local;
            cbMaterials.DisplayMemberPath = "Name";
            cbMaterials.SelectedValuePath = "Id";
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (cbSuppliers.SelectedItem == null || cbMaterials.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика и материал.");
                return;
            }

            if (!decimal.TryParse(txtCost.Text.Replace('.', ','), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal cost) || cost <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной.");
                return;
            }

            if (!dpDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите дату.");
                return;
            }

            _purchase.SupplierId = (int)cbSuppliers.SelectedValue;
            _purchase.MaterialId = (int)cbMaterials.SelectedValue;
            _purchase.Date = dpDate.SelectedDate.Value;
            _purchase.Cost = cost;
            _purchase.Price = price;

            if (_isNew)
                _context.Purchase.Add(_purchase);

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
