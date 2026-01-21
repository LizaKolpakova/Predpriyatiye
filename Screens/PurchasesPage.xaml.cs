using EnterpriceManagement.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using System.Windows.Data;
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
    /// Логика взаимодействия для PurchasesPage.xaml
    /// </summary>
    public partial class PurchasesPage : Page
    {
        private EnterpriceModel _context;

        public PurchasesPage()
        {
            InitializeComponent();
            _context = new EnterpriceModel();
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем связанные данные
            _context.Purchase
                .Include(p => p.Material)
                .Include(p => p.Supplier)
                .Load();

            dgPurchases.ItemsSource = _context.Purchase.Local;
        }

        private void OnAdd(object sender, RoutedEventArgs e)
        {
            var win = new PurchaseEditWindow(null, _context);
            if (win.ShowDialog() is true)
                LoadData();
        }

        private void OnViewStock(object sender, RoutedEventArgs e)
        {
            // Переключаемся на страницу остатков
            var parentWindow = Window.GetWindow(this) as MainWindow;
            parentWindow?.MainFrame.Navigate(new StockPage());
        }
    }
}
