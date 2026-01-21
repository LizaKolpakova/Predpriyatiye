using EnterpriceManagement.Model;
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

namespace EnterpriceManagement.Screens.Additional
{
    /// <summary>
    /// Логика взаимодействия для AssignmentEditWindow.xaml
    /// </summary>
    public partial class AssignmentEditWindow : Window
    {
        private EnterpriceModel _context;

        public AssignmentEditWindow(EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            LoadData();
        }

        private void LoadData()
        {
            // Загружаем активные (или все) заказы
            _context.ProductionOrder.Load();
            cbOrders.ItemsSource = _context.ProductionOrder.Local;
            cbOrders.DisplayMemberPath = "DisplayInfo"; // ← добавим вычисляемое свойство
            cbOrders.SelectedValuePath = "Id";

            // Сотрудники
            _context.Employee.Load();
            cbEmployees.ItemsSource = _context.Employee.Local;
            cbEmployees.DisplayMemberPath = "FullName";
            cbEmployees.SelectedValuePath = "Id";

            // Оборудование
            _context.Equipment.Load();
            cbEquipment.ItemsSource = _context.Equipment.Local;
            cbEquipment.DisplayMemberPath = "NameAndNumber";
            cbEquipment.SelectedValuePath = "Id";
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (cbOrders.SelectedItem == null)
            {
                MessageBox.Show("Выберите производственный заказ.");
                return;
            }

            var employeeSelected = cbEmployees.SelectedItem != null;
            var equipmentSelected = cbEquipment.SelectedItem != null;

            if (!employeeSelected && !equipmentSelected)
            {
                MessageBox.Show("Выберите хотя бы сотрудника или оборудование.");
                return;
            }

            var assignment = new OrderAssignment
            {
                OrderId = (int)cbOrders.SelectedValue,
                EmployeeId = employeeSelected ? (int?)cbEmployees.SelectedValue : null,
                EquipmentId = equipmentSelected ? (int?)cbEquipment.SelectedValue : null
            };

            try
            {
                _context.OrderAssignment.Add(assignment);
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
