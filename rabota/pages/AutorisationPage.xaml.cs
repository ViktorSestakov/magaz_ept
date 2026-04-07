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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace rabota.pages
{
    /// <summary>
    /// Логика взаимодействия для AutorisationPage.xaml
    /// </summary>
    public partial class AutorisationPage : Page
    {
        private User _currentUser = new User();
        public AutorisationPage()
        {
            InitializeComponent();
            DataContext = _currentUser;
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Register());
        }

        private void Enter_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            var existingUser = BD.context.User.FirstOrDefault(u => u.Login == _currentUser.Login && u.Password == _currentUser.Password);
            if (existingUser == null)
            {
                errors.AppendLine("Неверный Логин или пароль");
            }
            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }
            MessageBox.Show("Добро пожаловать " + existingUser.FIO, "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);

            // Проверяем роль пользователя
            if (existingUser.Role == true)
            {
                // Если админ - переходим на страницу с пользователями
                NavigationService.Navigate(new AdminPage(existingUser));
            }
            else
            {
                // Если обычный пользователь - переходим в каталог товаров
                NavigationService.Navigate(new ProductPage(existingUser));
            }
        }
    }
}