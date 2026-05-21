# ContactBook

WPF-приложение (.NET 8) — адресная книга с подходом **MVVM**, **SQLite** и **Entity Framework Core**.

## Быстрый старт

1. Клонируйте репозиторий с GitHub.
2. Откройте `ContactBook.sln` в Visual Studio 2022 (с workload **.NET desktop development**).
3. Нажмите **F5** (или **Ctrl+F5**).

Дополнительная настройка не нужна: NuGet-пакеты восстановятся автоматически, база SQLite создастся при первом запуске (миграции применяются в `App.OnStartup`).

### Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 (17.8+) с поддержкой WPF

## NuGet-пакеты

Уже указаны в `ContactBook.csproj`:

| Пакет | Назначение |
|-------|------------|
| `CommunityToolkit.Mvvm` | MVVM: `ObservableObject`, `[ObservableProperty]`, `[RelayCommand]` |
| `Microsoft.EntityFrameworkCore.Sqlite` | Провайдер SQLite для EF Core |
| `Microsoft.EntityFrameworkCore.Design` | Поддержка миграций (design-time) |
| `Microsoft.EntityFrameworkCore.Tools` | Команды `Add-Migration` / `Update-Database` в VS |

Установка вручную (если нужно):

```powershell
dotnet add package CommunityToolkit.Mvvm
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

## Структура проекта

```text
ContactBook/
├── ContactBook.sln
├── ContactBook.csproj
├── App.xaml / App.xaml.cs
├── MainWindow.xaml / MainWindow.xaml.cs
├── Models/
│   └── Contact.cs              # Модель + Data Annotations
├── Data/
│   ├── ContactBookDbContext.cs # EF Core DbContext
│   ├── ContactBookDbContextFactory.cs
│   ├── DatabasePaths.cs
│   ├── DatabaseInitializer.cs
│   └── Migrations/             # Миграции EF (в репозитории)
├── Services/
│   └── ContactService.cs       # CRUD-операции
└── ViewModels/
    └── MainViewModel.cs        # MVVM ViewModel
```

## База данных

- Файл: `contactbook.db` в папке с исполняемым файлом (`bin/Debug/net8.0-windows/` при отладке).
- Таблица `Contacts`: `Id`, `FirstName`, `LastName`, `Phone`, `Email`.
- При старте вызывается `Database.Migrate()` — схема всегда актуальна после `git pull`.

### Новая миграция (для разработчиков)

В **Package Manager Console** (проект по умолчанию — ContactBook):

```powershell
Add-Migration ИмяМиграции
Update-Database
```

Или из терминала:

```powershell
dotnet ef migrations add ИмяМиграции
dotnet ef database update
```

## Сборка из командной строки

```powershell
dotnet restore
dotnet build
dotnet run
```
