using System.Windows;
using NewsReaderApp.Views;

namespace NewsReaderApp
{
    public partial class MainWindow : Window
    {
        private int currentUserId;

        public MainWindow(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            MainFrame.Navigate(new FeedPage(currentUserId));

            btnFeed.Click += (s, e) => MainFrame.Navigate(new FeedPage(currentUserId));
            btnSubscriptions.Click += (s, e) => MainFrame.Navigate(new SubscriptionsPage(currentUserId));
            btnSearch.Click += (s, e) => MainFrame.Navigate(new SearchPage(currentUserId));
            btnProfile.Click += (s, e) => MainFrame.Navigate(new ProfilePage(currentUserId));
            btnLogout.Click += (s, e) =>
            {
                var login = new LoginWindow();
                login.Show();
                this.Close();
            };
        }
    }
}