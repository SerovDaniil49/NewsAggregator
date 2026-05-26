using System;
using System.Linq;
using System.Windows;
using NewsReaderApp.Models;

namespace NewsReaderApp.Views
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            btnRegister.Click += BtnRegister_Click;
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var db = new AppDbContext(App.GetDbContextOptions()))
                {
                    // Проверка существования пользователя
                    if (db.Users.Any(u => u.UserName == login))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Создание нового пользователя
                    var newUser = new User
                    {
                        UserName = login,
                        UserEmail = email,
                        PasswordHash = password,
                        RegDate = DateTime.Now,
                        SubscriptionType = "Free"
                    };

                    db.Users.Add(newUser);
                    db.SaveChanges();
                }

                MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при регистрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}