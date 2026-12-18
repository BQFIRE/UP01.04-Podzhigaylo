using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP01.Shoes
{
    internal partial class OrdersPage : UserControl
    {
        private readonly MainWindow main;
        private readonly CatalogPage catalog;
        private readonly bool isAdmin;

        internal OrdersPage(MainWindow main, CatalogPage catalog, bool isAdmin)
        {
            InitializeComponent();
            this.main = main;
            this.catalog = catalog;
            this.isAdmin = isAdmin;
            AddOrderButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            RefreshOrders();
        }

        private void RefreshOrders()
        {
            using (var context = Core.Open())
            {
                OrderList.ItemsSource = context.Order.AsNoTracking().Include(o => o.Status)
                    .Include(o => o.OrderPickUpPoint).Include(o => o.OrderProduct.Select(line => line.Product))
                    .OrderBy(o => o.ID).ToList();
            }
        }

        private void BackToCatalog(object sender, RoutedEventArgs e)
        {
            main.RunDatabaseAction(() => main.ReturnToCatalog(catalog));
        }

        private void LogOut(object sender, RoutedEventArgs e) => main.ShowLogin();

        private void AddOrder(object sender, RoutedEventArgs e) => OpenOrder(null);

        private void EditOrder(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(OrderList, (DependencyObject)e.OriginalSource) as ListBoxItem;
            if (item?.DataContext is Order order)
            {
                OpenOrder(order.ID);
            }
        }

        private void EditOrderWithEnter(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && OrderList.SelectedItem is Order order)
            {
                e.Handled = true;
                OpenOrder(order.ID);
            }
        }

        private void OpenOrder(int? id)
        {
            if (!isAdmin)
            {
                return;
            }
            main.RunDatabaseAction(() =>
            {
                var window = new OrderWindow(id) { Owner = main };
                if (window.ShowDialog() == true)
                {
                    RefreshOrders();
                }
            });
        }
    }
}
