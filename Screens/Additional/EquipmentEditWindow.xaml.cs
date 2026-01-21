using EnterpriceManagement.Model;
using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для EquipmentEditWindow.xaml
    /// </summary>
    public partial class EquipmentEditWindow : Window
    {
        private Equipment _equipment;
        private EnterpriceModel _context;
        private bool _isNew;

        public EquipmentEditWindow(Equipment equipment, EnterpriceModel context)
        {
            InitializeComponent();
            _context = context;
            if (equipment == null)
            {
                _equipment = new Equipment();
                _isNew = true;
                Title = "Добавить оборудование";
            }
            else
            {
                _equipment = equipment;
                _isNew = false;
                Title = "Редактировать оборудование";
                txtName.Text = equipment.Name;
                txtNumber.Text = equipment.Number;

                // Установка статуса в ComboBox
                for (int i = 0; i < cbStatus.Items.Count; i++)
                {
                    var item = (cbStatus.Items[i] as ComboBoxItem)?.Content?.ToString();
                    if (item == equipment.Status)
                    {
                        cbStatus.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Наименование и инвентарный номер обязательны.");
                return;
            }

            var status = (cbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
            if (string.IsNullOrEmpty(status))
            {
                MessageBox.Show("Выберите статус.");
                return;
            }

            _equipment.Name = txtName.Text.Trim();
            _equipment.Number = txtNumber.Text.Trim();
            _equipment.Status = status;

            if (_isNew)
                _context.Equipment.Add(_equipment);

            try
            {
                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                if ((bool)(ex.InnerException?.Message.Contains("UNIQUE")))
                    MessageBox.Show("Инвентарный номер уже существует.");
                else
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void OnCancel(object sender, RoutedEventArgs e) => Close();
    }
}
