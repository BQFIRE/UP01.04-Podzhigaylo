using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows;

namespace UP01.Shoes
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Logo.Source = PhotoFiles.Load("images/icon.png");
            Icon = PhotoFiles.Load("images/icon.ico");
            ShowLogin();
        }

        internal void ShowLogin()
        {
            UserName.Text = "";
            ShowPage(new LoginPage(this), "Вход");
        }

        internal void ShowCatalog(User user)
        {
            var catalog = new CatalogPage(this, user);
            UserName.Text = user == null ? "Гость" : user.Name + " — " + user.Role.Name;
            ShowPage(catalog, "Каталог");
        }

        internal void ShowOrders(CatalogPage catalog, User user)
        {
            ShowPage(new OrdersPage(this, catalog, user.RoleID == Core.AdministratorRole), "Заказы");
        }

        internal void ReturnToCatalog(CatalogPage catalog)
        {
            catalog.RefreshProducts();
            ShowPage(catalog, "Каталог");
        }

        internal void RunDatabaseAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception exception) when (exception is EntityException || exception is SqlException
                || exception is InvalidOperationException || exception is System.Configuration.ConfigurationErrorsException)
            {
                Trace.TraceError("{0}", exception);
                ShowMessage("Проверьте подключение к SQL Server и попробуйте снова.", "Не удалось получить данные",
                    MessageBoxImage.Error);
            }
        }

        internal void ShowMessage(string text, string title, MessageBoxImage image)
        {
            MessageBox.Show(this, text, title, MessageBoxButton.OK, image);
        }

        private void ShowPage(UIElement page, string title)
        {
            Screen.Content = page;
            Title = title + " — ООО «Обувь»";
        }
    }
}
