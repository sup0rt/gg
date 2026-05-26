using gg.Windows;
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

namespace gg
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            var user = ValidateUser();

            if(user == null)
            {
                return;
            }

            Core._currentUser = user;
            new ProductOrderWindow(user).Show();
            Close();
        }

        private User ValidateUser()
        {
            var user = Core.GetContext().User.FirstOrDefault(
                u => u.login == tbLogin.Text 
                && u.password == pbPassword.Password);

            return user;
        }

        private bool ValidateInput()
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(tbLogin.Text))
            {
                errors.AppendLine("");
            }

            if (string.IsNullOrWhiteSpace(pbPassword.Password))
            {
                errors.AppendLine("");
            }

            if(errors.Length > 0)
            {
                MessageHelper.ShowError(errors.ToString());
                return false;
            }

            return true;
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            new ProductOrderWindow().Show();
            Close();
        }
    }
}
