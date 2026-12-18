using System.Windows;
using System.Windows.Controls;

namespace UP01.Shoes
{
    internal partial class LoginPage : UserControl
    {
        private readonly MainWindow main;

        internal LoginPage(MainWindow main)
        {
            InitializeComponent();
            this.main = main;
            Loaded += (sender, e) => LoginBox.Focus();
        }

        private void LogIn(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password;
            if (login.Length == 0 || password.Length == 0)
            {
                main.ShowMessage("Введите логин и пароль.", "Вход", MessageBoxImage.Warning);
                return;
            }

            main.RunDatabaseAction(() =>
            {
                var user = Core.Authenticate(login, password);
                if (user == null)
                {
                    PasswordBox.Clear();
                    PasswordBox.Focus();
                    main.ShowMessage("Проверьте логин и пароль и повторите вход.", "Неверные учётные данные", MessageBoxImage.Warning);
                    return;
                }
                main.ShowCatalog(user);
            });
        }

        private void EnterAsGuest(object sender, RoutedEventArgs e)
        {
            main.RunDatabaseAction(() => main.ShowCatalog(null));
        }
    }
}
