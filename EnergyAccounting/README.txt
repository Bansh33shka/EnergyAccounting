Проект: EnergyAccounting (Учет энергопотребления и ЖКХ)
Стек: C#, .NET 8 (WPF), CommunityToolkit.Mvvm, Entity Framework Core, MS SQL Server (LocalDB), xUnit, Moq

1. СТРУКТУРА РЕШЕНИЯ

EnergyAccounting (основной проект)
├── Models/
│   └── MeterReading.cs           - сущность показаний счетчика (Id, Resource, PreviousReading, CurrentReading, Tariff, вычисляемые Consumption и Amount)
├── Services/
│   ├── IDataService.cs           - интерфейс доступа к данным
│   ├── DataService.cs            - реализация CRUD через EF Core (с начальным заполнением таблицы)
│   ├── IDialogService.cs         - интерфейс диалоговых окон
│   ├── WpfDialogService.cs       - реализация подтверждений через MessageBox
│   ├── INavigationService.cs     - интерфейс навигации и стека переходов
│   └── NavigationService.cs      - переключение ViewModel и история для кнопки «Назад»
├── ViewModels/
│   ├── ShellViewModel.cs         - управление главным окном-оболочкой и навигацией
│   ├── MainViewModel.cs          - главный экран (список записей, общий итог, удаление с подтверждением)
│   └── ReadingEditViewModel.cs   - экран добавления и редактирования записи (валидация CanSave)
├── Views/
│   ├── MainView.xaml             - разметка главного списка
│   └── ReadingEditView.xaml      - разметка формы создания/редактирования
├── Migrations/                   - миграции базы данных (InitialCreate)
├── AppDbContext.cs               - контекст EF Core, подключение к (localdb)\mssqllocaldb
├── App.xaml                      - DataTemplate для связывания ViewModel -> View (без StartupUri)
├── App.xaml.cs                   - настройка DI-контейнера (Microsoft.Extensions.DependencyInjection)
└── MainWindow.xaml               - окно-оболочка с меню навигации и ContentControl

EnergyAccounting.Tests (проект модульного тестирования)
├── MeterReadingTests.cs          - тесты расчетов расхода и суммы на граничных значениях
└── ViewModelsTests.cs            - тесты валидации CanSave, сохранения и удаления с изоляцией через Moq

2. УСТАНОВЛЕННЫЕ ПАКЕТЫ (NuGet)

В EnergyAccounting:
- CommunityToolkit.Mvvm
- Microsoft.Extensions.DependencyInjection
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools

В EnergyAccounting.Tests:
- xunit
- Moq
- coverlet.collector

3. БАЗА ДАННЫХ И МИГРАЦИИ

Строка подключения: Server=(localdb)\mssqllocaldb;Database=EnergyAccountingDb;Trusted_Connection=True;

Команды для развертывания БД (в Консоли диспетчера пакетов):
Add-Migration InitialCreate
Update-Database

4. ТЕСТИРОВАНИЕ И ПОКРЫТИЕ КОДА

Запуск тестов и сбор статистики покрытия (в терминале решения):
dotnet test --collect:"XPlat Code Coverage"

Генерация HTML-отчета (в папку coveragereport\index.html):
reportgenerator -reports:"EnergyAccounting.Tests\TestResults\*\coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html


5. ПРОТЕСТИРОВАННЫЕ СЦЕНАРИИ И УЯЗВИМЫЕ МЕСТА (ПЗ 16)

1. Расчет расхода и суммы при граничных показаниях (MeterReadingTests):
   - Нулевые показания (0 и 0) -> расход = 0, сумма = 0.
   - Одинаковые показания (500 и 500) -> нулевой расход без ошибок деления или округления.
   - Отрицательная разница (200 и 190) -> выявление уязвимости при прямом изменении свойств модели в обход UI.

2. Валидация ввода и блокировка сохранения (ReadingEditViewModel.CanSave):
   - Текущее показание меньше предыдущего (100 и 90) -> команда SaveCommand заблокирована (CanExecute = false).
   - Нулевой или отрицательный тариф (0 или -5) -> команда SaveCommand заблокирована (CanExecute = false).
   - Корректные данные (100, 120, тариф 45.5) -> сохранение разрешено, вызывается IDataService.Add() и возврат назад.

3. Изоляция диалога подтверждения при удалении (MainViewModel.DeleteReadingCommand):
   - Пользователь нажал «Нет» (мок IDialogService.Confirm возвращает false) -> запись не удаляется (IDataService.Delete не вызывается).
   - Пользователь нажал «Да» (мок IDialogService.Confirm возвращает true) -> запись корректно удаляется из БД и коллекции.
