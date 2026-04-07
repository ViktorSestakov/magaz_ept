using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace rabota.pages
{
    public partial class AdminPage : Page
    {
        private User admin;

        public AdminPage(User currentAdmin)
        {
            InitializeComponent();
            admin = currentAdmin;
            LoadUsers();
        }

        private void LoadUsers()
        {
            grids.ItemsSource = BD.context.User.ToList();
        }

        private void ChangeRole_Click(object sender, RoutedEventArgs e)
        {
            var user = grids.SelectedItem as User;

            if (user == null)
            {
                MessageBox.Show("Выберите пользователя!");
                return;
            }

            if (user.ID == admin.ID)
            {
                MessageBox.Show("Нельзя изменить свою роль!");
                return;
            }

            user.Role = !user.Role;
            BD.context.SaveChanges();
            LoadUsers();

            string newRole = user.Role == true ? "администратором" : "пользователем";
            MessageBox.Show($"Пользователь {user.FIO} теперь {newRole}!");
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AutorisationPage());
        }
    }
}