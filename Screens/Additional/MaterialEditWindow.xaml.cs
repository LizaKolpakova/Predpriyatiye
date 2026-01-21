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
    /// Логика взаимодействия для MaterialEditWindow.xaml
    /// </summary>
    public partial class MaterialEditWindow : Window
    {
        private Material _material;
        private EnterpriceModel _context;
        private bool _isNew;

        public MaterialEditWindow(Material material, EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            if (material == null)
            {
                _material = new Material();
                _isNew = true;
            }
            else
            {
                _material = material;
                txtName.Text = material.Name;
                txtUnit.Text = material.UnitOfMeasure;
                txtMinBalance.Text = material.MinBalance?.ToString(CultureInfo.InvariantCulture) ?? "";
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Наименование и единица измерения обязательны.");
                return;
            }

            if (!decimal.TryParse(txtMinBalance.Text.Replace('.', ','), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal minBalance) || minBalance < 0)
            {
                MessageBox.Show("Минимальный остаток должен быть неотрицательным числом.");
                return;
            }

            _material.Name = txtName.Text.Trim();
            _material.UnitOfMeasure = txtUnit.Text.Trim();
            _material.MinBalance = minBalance; 

            if (_isNew)
                _context.Material.Add(_material);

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
