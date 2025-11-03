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
using System.Windows.Shapes;
using UsersApp2;

namespace UsersApp2
{
    /// <summary>
    /// Логика взаимодействия для AuthWindow.xaml
    /// </summary>
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void Button_Auth_Click(object sender, RoutedEventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string pass = passBox.Password.Trim();

            if (login.Length < 5)
            {
                textBoxLogin.ToolTip = "Это поле введено не корректно!";
                textBoxLogin.Background = Brushes.DarkRed;
                return;
            }
            if (pass.Length < 5)
            {
                passBox.ToolTip = "Это поле введено не корректно!";
                passBox.Background = Brushes.DarkRed;
                return;
            }

            textBoxLogin.ToolTip = "";
            textBoxLogin.Background = Brushes.Transparent;
            passBox.ToolTip = "";
            passBox.Background = Brushes.Transparent;

            try
            {
                using (var db = new ApplicationContext())
                {
                    var authUser = db.Users.FirstOrDefault(u => u.Login == login && u.Pass == pass);
                    if (authUser != null)
                    {
                        MessageBox.Show("все хорошо");
                        var userPageWindow = new UserPageWindow();
                        userPageWindow.Show();
                        Hide();
                        return;
                    }
                }

                MessageBox.Show("пользователь не найден");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Button_Reg_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            Hide();
        }
    }
}

