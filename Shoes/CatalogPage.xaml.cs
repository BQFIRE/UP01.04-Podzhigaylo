using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace UP01.Shoes
{
    internal partial class CatalogPage : UserControl
    {
        private readonly MainWindow main;

        internal CatalogPage(MainWindow main, User user)
        {
            InitializeComponent();
            this.main = main;
            using (var context = Core.Open())
            {
                var products = context.Product.AsNoTracking().Include(p => p.Category).Include(p => p.Manufacturer)
                    .Include(p => p.Supplier).Include(p => p.ProductSize).OrderBy(p => p.ID).ToList();
                ProductList.ItemsSource = products;
                ProductCount.Text = $"Товаров в каталоге: {products.Count}";
            }
        }

        private void LogOut(object sender, RoutedEventArgs e) => main.ShowLogin();
    }
}
