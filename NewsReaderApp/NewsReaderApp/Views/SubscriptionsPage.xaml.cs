using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using NewsReaderApp.Models;

namespace NewsReaderApp.Views
{
    public partial class SubscriptionsPage : Page
    {
        private int currentUserId;

        public SubscriptionsPage(int userId)
        {
            InitializeComponent();
            currentUserId = userId;
            LoadSubscriptions();
            LoadAvailableSources();
        }

        private void LoadSubscriptions()
        {
            using (var db = new AppDbContext(App.GetDbContextOptions()))
            {
                var subs = db.Subscriptions
                    .Where(s => s.UserID == currentUserId && s.IsActive == 1)
                    .Select(s => new
                    {
                        s.SubID,
                        Type = s.SourceID != null ? "Источник" : "Категория",
                        Name = s.SourceID != null
                            ? db.NewsSources.FirstOrDefault(src => src.SourceID == s.SourceID).SourceName
                            : db.Categories.FirstOrDefault(cat => cat.CategoryID == s.CategoryID).CategoryName,
                        Date = s.CreatedDate.ToShortDateString()
                    })
                    .ToList();
                dgSubscriptions.ItemsSource = subs;
            }
        }

        private void LoadAvailableSources()
        {
            using (var db = new AppDbContext(App.GetDbContextOptions()))
            {
                // ID уже подписанных источников
                var subscribedSourceIds = db.Subscriptions
                    .Where(s => s.UserID == currentUserId && s.IsActive == 1 && s.SourceID != null)
                    .Select(s => s.SourceID.Value)
                    .ToList();

                var available = db.NewsSources
                    .Where(s => s.IsActive == 1 && !subscribedSourceIds.Contains(s.SourceID))
                    .Select(s => new { s.SourceID, s.SourceName, s.SourceType })
                    .ToList();

                dgSources.ItemsSource = available;
            }
        }

        private async void Unsubscribe_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            dynamic item = btn.DataContext;
            int subId = item.SubID;

            if (MessageBox.Show("Отписаться?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                using (var db = new AppDbContext(App.GetDbContextOptions()))
                {
                    var sub = await db.Subscriptions.FindAsync(subId);
                    if (sub != null)
                    {
                        db.Subscriptions.Remove(sub);
                        await db.SaveChangesAsync();
                    }
                }
                LoadSubscriptions();
                LoadAvailableSources();
            }
        }

        private async void Subscribe_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            dynamic item = btn.DataContext;
            int sourceId = item.SourceID;

            using (var db = new AppDbContext(App.GetDbContextOptions()))
            {
                var newSub = new Subscription
                {
                    UserID = currentUserId,
                    SourceID = sourceId,
                    CategoryID = null,
                    CreatedDate = DateTime.Now,
                    IsActive = 1
                };
                db.Subscriptions.Add(newSub);
                await db.SaveChangesAsync();
            }
            LoadSubscriptions();
            LoadAvailableSources();
            MessageBox.Show("Вы подписались на источник", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}