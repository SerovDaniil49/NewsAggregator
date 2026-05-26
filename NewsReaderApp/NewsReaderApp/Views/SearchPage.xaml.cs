using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using NewsReaderApp.Models;

namespace NewsReaderApp.Views
{
    public partial class SearchPage : Page
    {
        private int currentUserId;

        public SearchPage(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            btnSearch.Click += BtnSearch_Click;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Введите ключевое слово для поиска", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var db = new AppDbContext(App.GetDbContextOptions()))
            {
                var results = db.NewsArticles
                    .Where(a => a.Title.Contains(keyword) || a.Content.Contains(keyword))
                    .OrderByDescending(a => a.PublishDate)
                    .Select(a => new { a.Title, a.PublishDate, SourceName = db.NewsSources.FirstOrDefault(s => s.SourceID == a.SourceID).SourceName })
                    .ToList();

                lstResults.ItemsSource = results;

                if (!results.Any())
                    MessageBox.Show("Ничего не найдено", "Результаты", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}