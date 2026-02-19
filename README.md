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

