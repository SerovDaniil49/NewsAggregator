using System.Windows;
using System.Windows.Controls;
using AdminApp.Database;

namespace AdminApp.Views
{
    public partial class ReportsView : UserControl
    {
        public ReportsView()
        {
            InitializeComponent();
            btnNewsCount.Click += BtnNewsCount_Click;
            btnActiveSubs.Click += BtnActiveSubs_Click;
            btnRecentNews.Click += BtnRecentNews_Click;
        }

        private void BtnNewsCount_Click(object sender, RoutedEventArgs e)
        {
            string query = @"SELECT s.SourceName, COUNT(a.ArticleID) AS NewsCount
                             FROM NewsSources s
                             LEFT JOIN NewsArticles a ON s.SourceID = a.SourceID
                             GROUP BY s.SourceName
                             ORDER BY NewsCount DESC";
            dgReport.ItemsSource = DatabaseHelper.ExecuteQuery(query).DefaultView;
        }

        private void BtnActiveSubs_Click(object sender, RoutedEventArgs e)
        {
            string query = @"SELECT u.UserName, s.SourceName, c.CategoryName, sub.CreatedDate
                             FROM Subscriptions sub
                             LEFT JOIN Users u ON sub.UserID = u.UserID
                             LEFT JOIN NewsSources s ON sub.SourceID = s.SourceID
                             LEFT JOIN Categories c ON sub.CategoryID = c.CategoryID
                             WHERE sub.IsActive = 1";
            dgReport.ItemsSource = DatabaseHelper.ExecuteQuery(query).DefaultView;
        }

        private void BtnRecentNews_Click(object sender, RoutedEventArgs e)
        {
            string query = @"SELECT Title, PublishDate, SourceName
                             FROM NewsArticles
                             JOIN NewsSources ON NewsArticles.SourceID = NewsSources.SourceID
                             WHERE PublishDate >= DATEADD(day, -7, GETDATE())
                             ORDER BY PublishDate DESC";
            dgReport.ItemsSource = DatabaseHelper.ExecuteQuery(query).DefaultView;
        }
    }
}