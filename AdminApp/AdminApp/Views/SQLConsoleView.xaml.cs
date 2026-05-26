using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using AdminApp.Database;

namespace AdminApp.Views
{
    public partial class SQLConsoleView : UserControl
    {
        public SQLConsoleView()
        {
            InitializeComponent();
            btnExecute.Click += BtnExecute_Click;
            btnClear.Click += BtnClear_Click;
        }

        private void BtnExecute_Click(object sender, RoutedEventArgs e)
        {
            string query = txtQuery.Text.Trim();
            if (string.IsNullOrWhiteSpace(query))
            {
                MessageBox.Show("Введите SQL запрос", "Внимание");
                return;
            }

            try
            {
                // Пробуем выполнить как SELECT
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                dgResult.ItemsSource = dt.DefaultView;
                MessageBox.Show($"Возвращено строк: {dt.Rows.Count}", "Результат");
            }
            catch (Exception)
            {
                // Если не SELECT, пробуем как INSERT/UPDATE/DELETE
                try
                {
                    int rows = DatabaseHelper.ExecuteNonQuery(query);
                    MessageBox.Show($"Запрос выполнен. Затронуто строк: {rows}", "Результат");
                    dgResult.ItemsSource = null;
                }
                catch (Exception ex2)
                {
                    MessageBox.Show($"Ошибка: {ex2.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtQuery.Text = "";
            dgResult.ItemsSource = null;
        }
    }
}