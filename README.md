# Event Management System (Система управления событиями)

Учебный проект по Лабораторной работе №4 (GitHub: совместная работа, Pull Requests,
Issues, Projects). Вариант 1. Разработка в паре на C# / ASP.NET Core 8.

## Описание

Система позволяет организаторам создавать и редактировать события, а пользователям —
регистрироваться на мероприятия. Проект разделён на фронтенд и бэкенд.

## Архитектура

- **EventManagement.Shared** — общие модели (`Event`, `Registration`) и правила валидации.
- **EventManagement.Api** — Web API (бэкенд): CRUD событий и регистрация участников.
- **EventManagement.Web** — ASP.NET Core MVC (фронтенд): веб-интерфейс.

## Команда

- Студент 1 КОНФЛИКТ — фронтенд (EventManagement.Web)
- Студент 2 — бэкенд (EventManagement.Api)

## Запуск

Требуется .NET 9 SDK.

```bash
# восстановить зависимости и собрать
dotnet build

# запустить бэкенд (Web API)
dotnet run --project src/EventManagement.Api

# запустить фронтенд (в отдельном терминале)
dotnet run --project src/EventManagement.Web
```

API по умолчанию доступен на `https://localhost:7xxx/swagger`, фронтенд — на `https://localhost:5xxx/`.

## Лицензия

Учебный проект.
