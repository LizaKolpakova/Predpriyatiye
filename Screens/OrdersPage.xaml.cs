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
using System.Windows.Shapes;

namespace EnterpriceManagement.Screens
{
    /// <summary>
    /// Логика взаимодействия для OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private EnterpriceModel _context;

        public OrdersPage()
        {
            InitializeComponent();
            _context = new EnterpriceModel();
            LoadOrders();
        }

        private void LoadOrders()
        {
            _context.ProductionOrder
                .Include(o => o.Product)
                .Load();

            dgOrders.ItemsSource = _context.ProductionOrder.Local;
        }

        private void OnCreateOrder(object sender, RoutedEventArgs e)
        {
            var win = new OrderEditWindow(null, _context);
            if (win.ShowDialog() is true)
                LoadOrders();
        }

        private void OnChangeStatus(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is ProductionOrder order)
            {
                var win = new OrderStatusWindow(order.Status);
                if (win.ShowDialog() == true)
                {
                    order.Status = win.SelectedStatus;
                    try
                    {
                        _context.SaveChanges();
                        LoadOrders(); // обновить отображение
                    }
                    catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
                    {
                        MessageBox.Show("Ошибка сохранения статуса: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ.");
            }
        }

        private void OnCalculateMaterials(object sender, RoutedEventArgs e)
        {
            if (dgOrders.SelectedItem is ProductionOrder order)
            {
                var product = _context.Product.Find(order.ProductId);
                var bom = _context.BillOfMaterial
                    .Where(b => b.ProductId == product.Id)
                    .Include(b => b.Material)
                    .ToList();

                if (!bom.Any())
                {
                    MessageBox.Show($"Для продукции «{product.Name}» не задана спецификация.");
                    return;
                }

                var message = $"Требуемые материалы для {order.Cost} шт. «{product.Name}»:\n\n";
                foreach (var item in bom)
                {
                    var total = item.CostToUnit * order.Cost;
                    message += $"{item.Material.Name}: {total} {item.Material.UnitOfMeasure}\n";
                }

                MessageBox.Show(message, "Расчёт материалов", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Выберите заказ.");
            }
        }
    }
}
