using System.Windows;
using System.Windows.Controls;
using NewsReaderApp.Models;

namespace NewsReaderApp.Views
{
    public partial class ProfilePage : Page
    {
        private int currentUserId;

        public ProfilePage(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            LoadProfile();
            btnEdit.Click += BtnEdit_Click;
        }

        private void LoadProfile()
        {
            using (var db = new AppDbContext(App.GetDbContextOptions()))
            {
                var user = db.Users.Find(currentUserId);
                if (user != null)
                {
                    txtLogin.Text = user.UserName;
                    txtEmail.Text = user.UserEmail;
                    txtRegDate.Text = user.RegDate.ToShortDateString();
                    txtSubscription.Text = user.SubscriptionType;
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция редактирования профиля будет добавлена позже",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            // Здесь можно открыть окно редактирования с возможностью изменить Email, пароль и т.д.
        }
    }
}