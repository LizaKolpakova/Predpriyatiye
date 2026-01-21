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
    /// Логика взаимодействия для AssignmentsPage.xaml
    /// </summary>
    public partial class AssignmentsPage : Page
    {
        private EnterpriceModel _context;

        public AssignmentsPage()
        {
            InitializeComponent();
            _context = new EnterpriceModel();
            LoadAssignments();
        }

        private void LoadAssignments()
        {
            // Загружаем назначения с полными связями
            _context.OrderAssignment
                .Include(a => a.ProductionOrder.Product)
                .Include(a => a.Employee)
                .Include(a => a.Equipment)
                .Load();

            dgAssignments.ItemsSource = _context.OrderAssignment.Local;
        }

        private void OnAddAssignment(object sender, RoutedEventArgs e)
        {
            var win = new AssignmentEditWindow(_context);
            if (win.ShowDialog() is true)
            {
                // Обновляем список после добавления
                LoadAssignments();
            }
        }
    }
}
