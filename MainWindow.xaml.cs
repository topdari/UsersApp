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
using System.Windows.Media.Animation;
using System.Data.Entity.Infrastructure; // DbUpdateException
using System.Text;

namespace UsersApp2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        ApplicationContext db;
        public MainWindow()
        {
            InitializeComponent();
            EnsureSqliteDatabase();
            db = new ApplicationContext();
            DoubleAnimation bthAnimation = new DoubleAnimation();
            bthAnimation.From = 0;
            bthAnimation.To = 450;
            bthAnimation.Duration = TimeSpan.FromSeconds(5);
            regButton.BeginAnimation(Button.WidthProperty, bthAnimation);

        }
        private static void EnsureSqliteDatabase()
        {
            using (var ctx = new ApplicationContext())
            {
                ctx.Database.ExecuteSqlCommand(@"
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Login TEXT NOT NULL,
            Email TEXT NOT NULL,
            Pass  TEXT NOT NULL
        );");
            }
        }
        
        private async void Button_Reg_Click(object sender, RoutedEventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string pass = passBox.Password.Trim();
            string pass_2 = passBox_2.Password.Trim();
            string email = textBoxEmail.Text.Trim().ToLower();
            if (login.Length < 5)
            {
                textBoxLogin.ToolTip = "Это поле введено не корректно!";
                textBoxLogin.Background = Brushes.DarkRed;
            }
            else if (pass.Length < 5)
            {
                passBox.ToolTip = "Это поле введено не корректно!";
                passBox.Background = Brushes.DarkRed;
            }
            else if (pass != pass_2)
            {
                passBox_2.ToolTip = "Это поле введено не корректно!";
                passBox_2.Background = Brushes.DarkRed;
            }
            else if (email.Length < 5 || !email.Contains("@") || !email.Contains("."))
            {
                textBoxEmail.ToolTip = "Это поле введено не корректно!";
                textBoxEmail.Background = Brushes.DarkRed;
            }
            else
            {
                textBoxLogin.ToolTip = "";
                textBoxLogin.Background = Brushes.Transparent;
                passBox.ToolTip = "";
                passBox.Background = Brushes.Transparent;
                passBox_2.ToolTip = "";
                passBox_2.Background = Brushes.Transparent;
                textBoxEmail.ToolTip = "";
                textBoxEmail.Background = Brushes.Transparent;
                try
                {
                    User user = new User(login, email, pass);
                    db.Users.Add(user);
                    await db.SaveChangesAsync(); // без ConfigureAwait(false)
                    MessageBox.Show("Регистрация успешна!");
                    new AuthWindow().Show();
                    this.Hide();
                }
                catch (DbUpdateException ex)
                {
                    MessageBox.Show("Ошибка БД:\n" + Flatten(ex));
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Неожиданная ошибка:\n" + ex.ToString());
                }
            }
        }
        private static string Flatten(Exception ex)
        {
            var sb = new StringBuilder();
            for (var e = ex; e != null; e = e.InnerException)
                sb.AppendLine($"{e.GetType().Name}: {e.Message}");
            return sb.ToString();

        }

        private void Button_Window_Auth_Click(object sender, RoutedEventArgs e)
        {
            AuthWindow authWindow = new AuthWindow();
            authWindow.Show();
            this.Hide();
        }
    }
}

