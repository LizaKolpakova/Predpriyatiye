using EnterpriceManagement.Model;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для EmployeeEditWindow.xaml
    /// </summary>
    public partial class EmployeeEditWindow : Window
    {
        private Employee _employee;
        private EnterpriceModel _context;
        private bool _isNew;

        public EmployeeEditWindow(Employee employee, EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            if (employee == null)
            {
                _employee = new Employee();
                _isNew = true;
                Title = "Добавить сотрудника";
            }
            else
            {
                _employee = employee;
                _isNew = false;
                Title = "Редактировать сотрудника";
                txtSurname.Text = employee.Surname;
                txtName.Text = employee.Name;
                txtLastName.Text = employee.LastName ?? "";
                txtJob.Text = employee.JobTitle;
                txtDept.Text = employee.Department ?? "";
                txtBid.Text = employee.Bid?.ToString(CultureInfo.InvariantCulture) ?? "";


            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSurname.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtJob.Text))
            {
                MessageBox.Show("Фамилия, имя и должность обязательны.");
                return;
            }

            if (!decimal.TryParse(txtBid.Text.Replace('.', ','), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal bid) || bid < 0)
            {
                MessageBox.Show("Ставка должна быть неотрицательным числом.");
                return;
            }

            _employee.Surname = txtSurname.Text.Trim();
            _employee.Name = txtName.Text.Trim();
            _employee.LastName = string.IsNullOrWhiteSpace(txtLastName.Text) ? null : txtLastName.Text.Trim();
            _employee.JobTitle = txtJob.Text.Trim();
            _employee.Department = string.IsNullOrWhiteSpace(txtDept.Text) ? null : txtDept.Text.Trim();
            _employee.Bid = bid;

            if (_isNew)
                _context.Employee.Add(_employee);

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
