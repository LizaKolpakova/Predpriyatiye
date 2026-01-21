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
    /// Логика взаимодействия для MaterialsPage.xaml
    /// </summary>
    public partial class MaterialsPage : Page
    {
        private EnterpriceModel _context;

        public MaterialsPage()
        {
            InitializeComponent();
            _context = new EnterpriceModel();
            LoadData();
        }

        private void LoadData()
        {
            _context.Material.Load();
            dgMaterials.ItemsSource = _context.Material.Local;
        }

        private void OnAdd(object sender, RoutedEventArgs e)
        {
            var win = new MaterialEditWindow(null, _context);
            if (win.ShowDialog() is true)
                LoadData();
        }

        private void OnEdit(object sender, RoutedEventArgs e)
        {
            if (dgMaterials.SelectedItem is Material m)
            {
                var win = new MaterialEditWindow(m, _context);
                if (win.ShowDialog() is true)
                    LoadData();
            }
        }

        private void OnDelete(object sender, RoutedEventArgs e)
        {
            if (dgMaterials.SelectedItem is Material m)
            {
                if (MessageBox.Show($"Удалить материал «{m.Name}»?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Material.Remove(m);
                        _context.SaveChanges();
                        LoadData();
                    }
                    catch
                    {
                        MessageBox.Show("Невозможно удалить: материал используется в спецификациях или закупках.");
                    }
                }
            }
        }
    }
}
