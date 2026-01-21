using EnterpriceManagement.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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
    /// Логика взаимодействия для BillOfMaterialsEditWindow.xaml
    /// </summary>
    public partial class BillOfMaterialsEditWindow : Window
    {
        private BillOfMaterial _bom;
        private EnterpriceModel _context;
        private Product _product;
        private bool _isNew;

        public BillOfMaterialsEditWindow(Product product, BillOfMaterial bom, EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            _product = product;

            if (bom == null)
            {
                _bom = new BillOfMaterial { ProductId = product.Id };
                _isNew = true;
                Title = $"Добавить материал в «{product.Name}»";
            }
            else
            {
                _bom = bom;
                _isNew = false;
                Title = $"Редактировать материал в «{product.Name}»";
                txtQuantity.Text = bom.CostToUnit.ToString(CultureInfo.InvariantCulture);
            }

            LoadMaterials();
            if (!_isNew && _context.Material.Local.Any(m => m.Id == bom.MaterialId))
            {
                cbMaterials.SelectedValue = bom.MaterialId;
            }
        }

        private void LoadMaterials()
        {
            _context.Material.Load();
            cbMaterials.ItemsSource = _context.Material.Local;
            cbMaterials.DisplayMemberPath = "Name";
            cbMaterials.SelectedValuePath = "Id";
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (cbMaterials.SelectedItem == null)
            {
                MessageBox.Show("Выберите материал.");
                return;
            }

            if (!decimal.TryParse(
                    txtQuantity.Text.Replace('.', ','),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом.");
                return;
            }

            _bom.MaterialId = (int)cbMaterials.SelectedValue;
            _bom.CostToUnit = quantity;

            if (_isNew)
                _context.BillOfMaterial.Add(_bom);

            try
            {
                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                if ((bool)(ex.InnerException?.Message.Contains("UNIQUE")))
                    MessageBox.Show("Этот материал уже добавлен в спецификацию.");
                else
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void OnCancel(object sender, RoutedEventArgs e) => Close();
    }
}
