using EnterpriceManagement.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EnterpriceManagement.Screens.Additional
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private EnterpriceModel _context;
        private Product _product;
        private bool _isNew;

        public ProductEditWindow(Product product, EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            if (product == null)
            {
                _product = new Product();
                _isNew = true;
            }
            else
            {
                _product = product;
                txtArticul.Text = product.Articul;
                txtName.Text = product.Name;
                txtDescription.Text = product.Description;
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArticul.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Артикул и название обязательны.");
                return;
            }

            _product.Articul = txtArticul.Text.Trim();
            _product.Name = txtName.Text.Trim();
            _product.Description = txtDescription.Text.Trim();

            if (_isNew)
                _context.Product.Add(_product);

            try
            {
                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                if (ex.InnerException != null &&
                    ex.InnerException.Message.Contains("UNIQUE"))
                {
                    MessageBox.Show("Артикул уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void OnCancel(object sender, RoutedEventArgs e) => Close();
    }
}
