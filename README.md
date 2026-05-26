# NewsAggregator

Система автоматизации агрегации новостей из различных источников (RSS/API).

##  Описание проекта

Проект включает два приложения:
- **AdminApp** – приложение администратора (WPF, ADO.NET) для управления источниками, новостями, пользователями и подписками.
- **NewsReaderApp** – приложение пользователя (WPF, Entity Framework) для просмотра персонализированной ленты новостей, управления подписками и поиска.

##  Технологии

- **Язык:** C# (.NET 8)
- **UI:** WPF (Windows Presentation Foundation)
- **База данных:** Microsoft SQL Server
- **Доступ к данным:** ADO.NET (AdminApp), Entity Framework Core (NewsReaderApp)


##  База данных

База данных `NewsAggregatorSimple` содержит 5 таблиц:

- `NewsSources` – источники новостей
- `NewsArticles` – новостные статьи
- `Users` – пользователи
- `Categories` – категории (с иерархией)
- `Subscriptions` – подписки пользователей на источники/категории

##  Установка и запуск

### Требования

- Windows 10/11
- Visual Studio 2022 (с поддержкой .NET 8)
- SQL Server (Express или Developer)

### Клонирование репозитория

```bash
git clone https://github.com/ваш_логин/NewsAggregator.git
cd NewsAggregator

   Настройка базы данных
Откройте SQL Server Management Studio (SSMS).

Выполните скрипт создания базы данных (файл DatabaseScript.sql).

Убедитесь, что база называется NewsAggregatorSimple.

Шаг 3. Настройка строк подключения
Для AdminApp (AdminApp/App.config):
xml
<connectionStrings>
    <add name="NewsDB" 
         connectionString="Server=ВАШ_СЕРВЕР;Database=NewsAggregatorSimple;Trusted_Connection=True;"
         providerName="System.Data.SqlClient"/>
</connectionStrings>
Для NewsReaderApp (NewsReaderApp/appsettings.json):
json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=ВАШ_СЕРВЕР;Database=NewsAggregatorSimple;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;"
  }
}
Замените ВАШ_СЕРВЕР на имя вашего SQL Server (например, DESKTOP-NO66FK8\SQLEXPRESS или localhost).

Шаг 4. Сборка и запуск
Откройте NewsAggregator.sln в Visual Studio.

Восстановите пакеты NuGet (правой кнопкой по решению → Восстановить пакеты NuGet).

Установите AdminApp или NewsReaderApp как стартовый проект (правой кнопкой → Назначить запускаемым проектом).

Нажмите F5.