using System;

namespace AdminApp.Models
{
    public class User
    {
        public int UserID { get; set; }           // ID пользователя (первичный ключ)
        public string UserName { get; set; }      // Логин пользователя
        public string UserEmail { get; set; }     // Email пользователя
        public string PasswordHash { get; set; }  // Хэш пароля (не сам пароль!)
        public DateTime RegDate { get; set; }     // Дата регистрации
        public string SubscriptionType { get; set; } // Тип подписки: Free или Premium
    }
}