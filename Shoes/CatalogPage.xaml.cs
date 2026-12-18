using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace UP01.Shoes
{
    internal partial class CatalogPage : UserControl
    {
        private readonly MainWindow main;
        private readonly User user;
        private readonly bool canUseTools;
        private readonly bool isAdmin;
        private List<Product> products;

        internal CatalogPage(MainWindow main, User user)
        {
            InitializeComponent();
            this.main = main;
            this.user = user;
            canUseTools = user != null && user.RoleID >= Core.ManagerRole;
            isAdmin = user?.RoleID == Core.AdministratorRole;
            OrdersButton.Visibility = canUseTools ? Visibility.Visible : Visibility.Collapsed;
            CatalogTools.Visibility = OrdersButton.Visibility;
            AddProductButton.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            SortBox.ItemsSource = new[]
            {
                "Без сортировки", "Остаток ↑", "Остаток ↓"
            };
            SortBox.SelectedIndex = 0;
            RefreshProducts();
            if (canUseTools)
            {
                using (var context = Core.Open())
                {
                    var suppliers = context.Supplier.OrderBy(item => item.Name).Select(item => item.Name).ToList();
                    suppliers.Insert(0, "Все поставщики");
                    SupplierBox.ItemsSource = suppliers;
                    SupplierBox.SelectedIndex = 0;
                }
            }
        }

        internal void RefreshProducts()
        {
            using (var context = Core.Open())
            {
                products = context.Product.AsNoTracking().Include(p => p.Category).Include(p => p.Manufacturer)
                    .Include(p => p.Supplier).Include(p => p.ProductSize).OrderBy(p => p.ID).ToList();
            }
            UpdateList();
        }

        private void SearchChanged(object sender, TextChangedEventArgs e) => UpdateList();

        private void SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateList();

        private void UpdateList()
        {
            if (products == null)
            {
                return;
            }

            IEnumerable<Product> result = products;
            if (canUseTools)
            {
                var words = SearchBox.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
                result = result.Where(product => product.Matches(words));
                if (SupplierBox.SelectedIndex > 0 && SupplierBox.SelectedItem is string supplier)
                {
                    result = result.Where(product => product.Supplier.Name == supplier);
                }
                switch (SortBox.SelectedIndex)
                {
                    case 1:
                        result = result.OrderBy(p => p.Quantity);
                        break;
                    case 2:
                        result = result.OrderByDescending(p => p.Quantity);
                        break;
                }
            }

            var items = result.ToList();
            ProductList.ItemsSource = items;
            ProductCount.Text = items.Count == 0 ? "Товары не найдены" : $"Показано товаров: {items.Count} из {products.Count}";
        }

        private void ShowOrders(object sender, RoutedEventArgs e)
        {
            if (canUseTools)
            {
                main.RunDatabaseAction(() => main.ShowOrders(this, user));
            }
        }

        private void LogOut(object sender, RoutedEventArgs e) => main.ShowLogin();

        private void AddProduct(object sender, RoutedEventArgs e) => OpenProduct(null);

        private void EditProduct(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(ProductList, (DependencyObject)e.OriginalSource) as ListBoxItem;
            if (item?.DataContext is Product product)
            {
                OpenProduct(product.ID);
            }
        }

        private void EditProductWithEnter(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && ProductList.SelectedItem is Product product)
            {
                e.Handled = true;
                OpenProduct(product.ID);
            }
        }

        private void OpenProduct(int? id)
        {
            if (!isAdmin)
            {
                return;
            }
            main.RunDatabaseAction(() =>
            {
                var window = new ProductWindow(id) { Owner = main };
                if (window.ShowDialog() == true)
                {
                    RefreshProducts();
                }
            });
        }
    }
}
