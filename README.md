# LocalExpenses

Локальное приложение для учёта месячных затрат.

## Запуск

```bash
dotnet run --project LocalExpenses.App
```

Сервер слушает только `http://localhost:8808`.

База данных: `%AppData%\LocalExpensesTracker\data.db`.

## Публикация single-file EXE

```bash
dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true /p:SelfContained=true /p:IncludeNativeLibrariesForSelfExtract=true
```

## Форматы импорта

- Альфа: `.xlsx` (секция **Операции по счету**)
- Ozon: `.pdf` (текстовый, не скан)
- Тинькофф: TODO

## Безопасность

- Мастер-пароль на PBKDF2
- Cookie auth
- Первичная установка пароля при первом входе


## Решение проблемы NETSDK1004 (project.assets.json не найден)

Если Visual Studio показывает `NETSDK1004`:

1. Убедитесь, что установлен .NET SDK 8.x (рекомендуется 8.0.100+).
2. Выполните восстановление пакетов из корня репозитория:

```bash
dotnet restore LocalExpenses.sln
```

3. Если папки `obj`/`bin` были повреждены, удалите их и повторите restore/build:

```bash
dotnet clean LocalExpenses.sln
dotnet restore LocalExpenses.sln
dotnet build LocalExpenses.sln
```

4. В Visual Studio: **Tools → NuGet Package Manager → Package Sources** и проверьте, что доступен `nuget.org`
   (`https://api.nuget.org/v3/index.json`).

В репозитории добавлены `global.json` (фиксация SDK на .NET 8) и `NuGet.config` (явный источник nuget.org), чтобы избежать подобных проблем.
