using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using AdminApp.Database;

namespace AdminApp.Views
{
    public partial class SourcesView : UserControl
    {
        private int? selectedId = null;

        public SourcesView()
        {
            InitializeComponent();
            LoadData();

            // Привязываем кнопки к методам
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnSave.Click += BtnSave_Click;
            dgSources.SelectionChanged += DgSources_SelectionChanged;
        }

        private void LoadData()
        {
            string query = "SELECT SourceID, SourceName, SourceType, SourceURL, IsActive, DateAdded FROM NewsSources";
            dgSources.ItemsSource = DatabaseHelper.ExecuteQuery(query).DefaultView;
        }

        private void DgSources_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSources.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgSources.SelectedItem;
                selectedId = Convert.ToInt32(row["SourceID"]);
                txtName.Text = row["SourceName"].ToString();
                txtUrl.Text = row["SourceURL"].ToString();

                // Устанавливаем выбранный тип в ComboBox
                string type = row["SourceType"].ToString();
                foreach (ComboBoxItem item in cmbType.Items)
                {
                    if (item.Content.ToString() == type)
                        cmbType.SelectedItem = item;
                }
                chkActive.IsChecked = Convert.ToInt32(row["IsActive"]) == 1;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            selectedId = null;
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранный источник?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                string query = "DELETE FROM NewsSources WHERE SourceID = @id";
                SqlParameter[] param = { new SqlParameter("@id", selectedId) };
                DatabaseHelper.ExecuteNonQuery(query, param);
                LoadData();
                ClearForm();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            ClearForm();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название источника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUrl.Text))
            {
                MessageBox.Show("Введите URL источника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string sourceType = (cmbType.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "RSS";
            int isActive = chkActive.IsChecked == true ? 1 : 0;

            if (selectedId == null)
            {
                // Добавление новой записи
                string query = @"INSERT INTO NewsSources (SourceName, SourceType, SourceURL, IsActive, DateAdded) 
                                 VALUES (@name, @type, @url, @active, GETDATE())";
                SqlParameter[] param = {
                    new SqlParameter("@name", txtName.Text),
                    new SqlParameter("@type", sourceType),
                    new SqlParameter("@url", txtUrl.Text),
                    new SqlParameter("@active", isActive)
                };
                DatabaseHelper.ExecuteNonQuery(query, param);
                MessageBox.Show("Источник добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // Обновление существующей записи
                string query = @"UPDATE NewsSources 
                                 SET SourceName = @name, SourceType = @type, SourceURL = @url, IsActive = @active 
                                 WHERE SourceID = @id";
                SqlParameter[] param = {
                    new SqlParameter("@name", txtName.Text),
                    new SqlParameter("@type", sourceType),
                    new SqlParameter("@url", txtUrl.Text),
                    new SqlParameter("@active", isActive),
                    new SqlParameter("@id", selectedId)
                };
                DatabaseHelper.ExecuteNonQuery(query, param);
                MessageBox.Show("Источник обновлён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            LoadData();
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Text = "";
            txtUrl.Text = "";
            cmbType.SelectedIndex = 0;
            chkActive.IsChecked = true;
            selectedId = null;
        }
    }
}