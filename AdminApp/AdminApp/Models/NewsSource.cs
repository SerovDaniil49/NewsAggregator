using System;

namespace AdminApp.Models
{
    public class NewsSource
    {
        public int SourceID { get; set; }      // ID источника (первичный ключ)
        public string SourceName { get; set; } // Название источника (BBC, CNN...)
        public string SourceType { get; set; } // Тип: RSS, API, ATOM
        public string SourceURL { get; set; }  // Адрес источника
        public int IsActive { get; set; }      // 1 - активен, 0 - неактивен
        public DateTime DateAdded { get; set; } // Дата добавления в систему
    }
}