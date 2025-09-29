# NewsPortal

Двуязычный новостной портал на ASP.NET Core MVC, разработанный в рамках тестового задания для компании PRAS.

## Функциональность

- Просмотр новостей 
- Поддержка русской и английской локалей
- Административная панель для управления контентом
- Адаптивный дизайн (Bootstrap 5)
- Ленивая подгрузка новостей без перезагрузки страницы

## Технологии

- **Backend:** ASP.NET Core 7, Entity Framework Core  
- **Frontend:** Bootstrap 5, JavaScript (ES6+)  
- **Database:** PostgreSQL  
- **Localization:** ASP.NET Core Localization  
- **Architecture:** ASP.NET Core MVC, Repository Pattern, разделение на слои (Domain / Infrastructure / Web)  

## Установка и запуск

1. Клонировать репозиторий  
2. Настроить подключение к PostgreSQL в `.env` файле  
3. Выполнить миграции базы данных  
4. Запустить приложение  

## Структура проекта

- `NewsPortal.Domain` — доменные модели  
- `NewsPortal.Infrastructure` — репозитории, контекст БД  
- `NewsPortal.Web` — контроллеры, представления, ресурсы локализации  

## Особенности реализации

- Валидация данных на клиенте и сервере  
- Ленивая подгрузка новостей (пагинация на фронтенде)  
- Локализация интерфейса через ASP.NET Core Localization  