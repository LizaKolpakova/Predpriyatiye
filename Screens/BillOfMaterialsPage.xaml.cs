using EnterpriceManagement.Model;
using EnterpriceManagement.Screens.Additional;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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

namespace EnterpriceManagement.Screens
{
    /// <summary>
    /// Логика взаимодействия для BillOfMaterialsPage.xaml
    /// </summary>
    public partial class BillOfMaterialsPage : Page
    {
        private EnterpriceModel _context;
        private Product _selectedProduct;

        public BillOfMaterialsPage()
        {
            InitializeComponent();
            _context = new EnterpriceModel();
            LoadProducts();
        }

        private void LoadProducts()
        {
            _context.Product.Load();
            cbProducts.ItemsSource = _context.Product.Local;
            cbProducts.DisplayMemberPath = "Name";
            cbProducts.SelectedValuePath = "Id";
        }

        private void OnProductSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbProducts.SelectedItem is Product product)
            {
                _selectedProduct = product;
                LoadBomForProduct(product.Id);
            }
        }

        private void LoadBomForProduct(int productId)
        {
            var bom = _context.BillOfMaterial
                .Where(b => b.ProductId == productId)
                .Include(b => b.Material) // подгружаем связанный Material
                .ToList();

            dgBom.ItemsSource = bom;
        }

        private void OnAddMaterial(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Сначала выберите продукцию.");
                return;
            }

            var win = new BillOfMaterialsEditWindow(_selectedProduct, null, _context);
            if (win.ShowDialog() is true)
            {
                LoadBomForProduct(_selectedProduct.Id);
            }
        }

        private void OnDelete(object sender, RoutedEventArgs e)
        {
            if (dgBom.SelectedItem is BillOfMaterial item)
            {
                if (MessageBox.Show($"Удалить материал «{item.Material.Name}» из спецификации?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _context.BillOfMaterial.Remove(item);
                    _context.SaveChanges();
                    LoadBomForProduct(_selectedProduct.Id);
                }
            }
        }
    }
}
