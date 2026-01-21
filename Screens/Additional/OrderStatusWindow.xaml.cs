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
    /// Логика взаимодействия для OrderStatusWindow.xaml
    /// </summary>
    public partial class OrderStatusWindow : Window
    {
        public string SelectedStatus { get; private set; }

        public OrderStatusWindow(string currentStatus)
        {
            InitializeComponent();
            // Установить текущий статус как выбранный
            for (int i = 0; i < cbStatus.Items.Count; i++)
            {
                if ((cbStatus.Items[i] as ComboBoxItem)?.Content?.ToString() == currentStatus)
                {
                    cbStatus.SelectedIndex = i;
                    break;
                }
            }
        }

        private void OnOk(object sender, RoutedEventArgs e)
        {
            SelectedStatus = (cbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString();
            DialogResult = true;
            Close();
        }

        private void OnCancel(object sender, RoutedEventArgs e) => Close();
    }
}
