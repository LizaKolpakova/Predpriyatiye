using EnterpriceManagement.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using EnterpriceManagement.Screens.Additional;

namespace EnterpriceManagement.Screens
{
    /// <summary>
    /// Логика взаимодействия для ProductsPage.xaml
    /// </summary>
    public partial class ProductsPage : Page
    {
        private EnterpriceModel _context;

        public ProductsPage()
        {
            InitializeComponent();
            _context = new EnterpriceModel();
            LoadData();
        }

        private void LoadData()
        {
            _context.Product.Load();
            dgProducts.ItemsSource = _context.Product.Local;
        }

        private void OnAdd(object sender, RoutedEventArgs e)
        {
            var win = new ProductEditWindow(null, _context);
            if (win.ShowDialog() == true)
                LoadData();
        }

        private void OnEdit(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product p)
            {
                var win = new ProductEditWindow(p, _context);
                if (win.ShowDialog() == true)
                    LoadData();
            }
        }

        private void OnDelete(object sender, RoutedEventArgs e)
        {
            if (dgProducts.SelectedItem is Product p)
            {
                if (MessageBox.Show($"Удалить «{p.Name}»?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Product.Remove(p);
                        _context.SaveChanges();
                        LoadData();
                    }
                    catch
                    {
                        MessageBox.Show("Невозможно удалить: есть зависимые записи.");
                    }
                }
            }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
        }
    }
}
