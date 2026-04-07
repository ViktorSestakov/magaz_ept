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
    /// Логика взаимодействия для Register.xaml
    /// </summary>
    public partial class Register : Page
    {
        private User _currentUser = new User();
        public Register()
        {
            InitializeComponent();
            DataContext = _currentUser;
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (string.IsNullOrWhiteSpace(_currentUser.FIO))
                errors.AppendLine("Укажите ФИО");
            if (string.IsNullOrWhiteSpace(_currentUser.Login))
                errors.AppendLine("Укажите Login");
            if (string.IsNullOrWhiteSpace(_currentUser.Password))
                errors.AppendLine("Укажите пароль");

            if (fio.Text.Length > 50)
            {
                errors.AppendLine("ФИО превышает лимиты");
            }

            if (login.Text.Length > 15)
            {
                errors.AppendLine("Логин превышает лимиты");
            }

            if (pass.Text.Length > 10)
            {
                errors.AppendLine("Пароль превышает лимиты");
            }

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            // Устанавливаем роль по умолчанию для обычного пользователя
            _currentUser.Role = false;

            if (_currentUser.ID == 0)
            {
                BD.context.User.Add(_currentUser);
            }
            try
            {
                BD.context.SaveChanges();
                MessageBox.Show("Регистрация успешно завершена!", "Сообщение", MessageBoxButton.OK, MessageBoxImage.Information);
                // Переход на страницу с продуктами
                NavigationService.Navigate(new ProductPage(_currentUser));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Auto_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AutorisationPage());
        }
    }
}