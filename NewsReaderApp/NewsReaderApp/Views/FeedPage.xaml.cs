using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NewsReaderApp.Models;

namespace NewsReaderApp.Views
{
    public partial class FeedPage : Page
    {
        private int userId;

        public FeedPage(int userId)
        {
            InitializeComponent();
            this.userId = userId;
            LoadFeed();
        }

        private void LoadFeed()
        {
            try
            {
                using (var db = new AppDbContext(App.GetDbContextOptions()))
                {
                    // Получаем ID источников, на которые подписан пользователь
                    var sourceIds = db.Subscriptions
                        .Where(s => s.UserID == userId && s.IsActive == 1 && s.SourceID != null)
                        .Select(s => s.SourceID.Value)
                        .ToList();

                    // Получаем новости из этих источников
                    var news = db.NewsArticles
                        .Where(a => sourceIds.Contains(a.SourceID))
                        .OrderByDescending(a => a.PublishDate)
                        .Select(a => new { a.Title, a.PublishDate, SourceName = db.NewsSources.FirstOrDefault(s => s.SourceID == a.SourceID).SourceName })
                        .ToList();

                    lstNews.ItemsSource = news;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ленты: {ex.Message}\n\n{ex.StackTrace}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}