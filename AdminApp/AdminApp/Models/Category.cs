namespace AdminApp.Models
{
    public class Category
    {
        public int CategoryID { get; set; }       // ID категории (первичный ключ)
        public string CategoryName { get; set; }  // Название категории (Политика, Экономика...)
        public string Description { get; set; }   // Описание категории
        public int? ParentID { get; set; }        // Родительская категория (может быть NULL)
        public int IsActive { get; set; }         // 1 - активна, 0 - скрыта
        public int SortOrder { get; set; }        // Порядок сортировки
    }
}