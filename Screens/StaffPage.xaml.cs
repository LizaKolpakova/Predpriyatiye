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
    /// Логика взаимодействия для StaffPage.xaml
    /// </summary>
    public partial class StaffPage : Page
    {
        private EnterpriceModel _context;

        public StaffPage()
        {
            InitializeComponent();
            _context = new EnterpriceModel(); // ← замените на имя вашего контекста!
            LoadData();
        }

        private void LoadData()
        {
            _context.Employee.Load();
            dgEmployees.ItemsSource = _context.Employee.Local;

            _context.Equipment.Load();
            dgEquipment.ItemsSource = _context.Equipment.Local;
        }

        private void OnAddEmployee(object sender, RoutedEventArgs e)
        {
            var win = new EmployeeEditWindow(null, _context);
            if (win.ShowDialog() is true)
                LoadData();
        }

        private void OnAddEquipment(object sender, RoutedEventArgs e)
        {
            var win = new EquipmentEditWindow(null, _context);
            if (win.ShowDialog() is true)
                LoadData();
        }
    }
}
