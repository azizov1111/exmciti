# People, Cities and Countries

Учебный проект на C# и ASP.NET Core Web API.

## Структура

- Domain — классы Person, City, Country.
- Infrastructure — AppDbContext и подключение SQLite.
- ConsoleApp — простое консольное приложение.
- WebApi — контроллеры, CRUD, Swagger, middleware и pagination.

## Команды создания решения

```bash
dotnet new sln -n MyApp
dotnet new classlib -n Domain
dotnet new classlib -n Infrastructure
dotnet new console -n ConsoleApp
dotnet new webapi -n WebApi

dotnet sln MyApp.slnx add Domain Infrastructure ConsoleApp WebApi
dotnet add Infrastructure reference Domain
dotnet add ConsoleApp reference Domain Infrastructure
dotnet add WebApi reference Domain Infrastructure
```

После этого замени созданные файлы содержимым из этого проекта.

## Запуск

Из папки MyApp:

```bash
dotnet restore
dotnet run --project WebApi
```

Открой адрес Swagger, который будет показан в терминале, и добавь `/swagger`.

База SQLite `people.db` создаётся автоматически при первом запуске.

## Pagination

Пример:

```text
GET /api/people?page=1&pageSize=5
GET /api/cities?page=1&pageSize=5
GET /api/countries?page=1&pageSize=5
```

## Дополнительные запросы

```text
GET /api/people/city/1
GET /api/cities/country/1
```

## CRUD

Для People, Cities и Countries есть GET, POST, PUT и DELETE.
# exmciti
