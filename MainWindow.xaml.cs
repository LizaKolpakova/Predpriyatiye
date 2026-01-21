using EnterpriceManagement.Screens;
using System.Windows;

namespace EnterpriceManagement
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new ProductsPage());
        }

        private void NavToProducts(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ProductsPage());
        private void NavToMaterials(object sender, RoutedEventArgs e) => MainFrame.Navigate(new MaterialsPage());
        private void NavToBom(object sender, RoutedEventArgs e) => MainFrame.Navigate(new BillOfMaterialsPage());
        private void NavToPurchases(object sender, RoutedEventArgs e) => MainFrame.Navigate(new PurchasesPage());
        private void NavToOrders(object sender, RoutedEventArgs e) => MainFrame.Navigate(new OrdersPage());
        private void NavToStaff(object sender, RoutedEventArgs e) => MainFrame.Navigate(new StaffPage());
        private void NavToAssignments(object sender, RoutedEventArgs e) => MainFrame.Navigate(new AssignmentsPage());
    }
}
