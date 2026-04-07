using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace rabota.pages
{
    public partial class ProductPage : Page
    {
        private Product selectedProduct;

        public ProductPage(User user)
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            ProductsGrid.ItemsSource = BD.context.Product.ToList();
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedProduct = ProductsGrid.SelectedItem as Product;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var name = InputBox("Название:");
            if (string.IsNullOrEmpty(name)) return;

            var price = InputBox("Цена:");
            if (!decimal.TryParse(price, out decimal p)) return;

            var count = InputBox("Количество:");
            if (!int.TryParse(count, out int c)) return;

            BD.context.Product.Add(new Product { Название = name, Цена = p, Количество = c });
            BD.context.SaveChanges();
            LoadProducts();
            MessageBox.Show("Добавлено!");
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            var name = InputBox("Название:", selectedProduct.Название);
            if (string.IsNullOrEmpty(name)) return;

            var price = InputBox("Цена:", selectedProduct.Цена.ToString());
            if (!decimal.TryParse(price, out decimal p)) return;

            var count = InputBox("Количество:", selectedProduct.Количество.ToString());
            if (!int.TryParse(count, out int c)) return;

            selectedProduct.Название = name;
            selectedProduct.Цена = p;
            selectedProduct.Количество = c;
            BD.context.SaveChanges();
            LoadProducts();
            MessageBox.Show("Изменено!");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            if (MessageBox.Show("Удалить?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                BD.context.Product.Remove(selectedProduct);
                BD.context.SaveChanges();
                LoadProducts();
                MessageBox.Show("Удалено!");
            }
        }

        private string InputBox(string text, string def = "")
        {
            var win = new Window
            {
                Title = text,
                Width = 300,
                Height = 120,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            var panel = new StackPanel { Margin = new Thickness(10) };
            var box = new TextBox { Text = def, Margin = new Thickness(0, 10, 0, 10) };
            var btn = new Button { Content = "OK", Width = 60 };

            panel.Children.Add(new TextBlock { Text = text });
            panel.Children.Add(box);
            panel.Children.Add(btn);
            win.Content = panel;

            string res = null;
            btn.Click += (s, e) => { res = box.Text; win.Close(); };
            win.ShowDialog();

            return res;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AutorisationPage());
        }
    }
}