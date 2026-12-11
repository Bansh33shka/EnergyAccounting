# EnergyAccounting — Учет энергопотребления и ЖКХ (Вариант № 2)

Настольное WPF-приложение на базе **.NET 8**, разработанное в рамках практических занятий № 13–16.

## Стек технологий
* **Платформа и UI:** C#, .NET 8, WPF
* **Архитектура:** MVVM (`CommunityToolkit.Mvvm`), DI (`Microsoft.Extensions.DependencyInjection`), навигация со стеком переходов
* **База данных:** Entity Framework Core + MS SQL Server (`LocalDB`)
* **Тестирование и покрытие:** `xUnit`, `Moq`, `Coverlet`, `ReportGenerator`

## Структура решения
* **`EnergyAccounting`** — основной проект (Models, Services, ViewModels, Views, Migrations, `AppDbContext`)
* **`EnergyAccounting.Tests`** — проект модульного тестирования (`MeterReadingTests`, `ViewModelsTests`)

## Протестированные сценарии и уязвимые места (ПЗ 16)
1. **Расчет расхода и суммы при граничных показаниях (`MeterReadingTests`):**
   * Нулевые показания (`0` и `0`) $\rightarrow$ расход = `0`, сумма = `0`.
   * Одинаковые показания (`500` и `500`) $\rightarrow$ нулевой расход.
   * Отрицательная разница (`200` и `190`) $\rightarrow$ проверка поведения модели при прямом изменении свойств в обход UI.
2. **Валидация ввода и блокировка сохранения (`ReadingEditViewModel.CanSave`):**
   * Текущее показание меньше предыдущего (`100` и `90`) $\rightarrow$ команда `SaveCommand` заблокирована (`CanExecute = false`).
   * Нулевой или отрицательный тариф (`0` или `-5`) $\rightarrow$ команда `SaveCommand` заблокирована (`CanExecute = false`).
   * Корректные данные (`100`, `120`, тариф `45.5`) $\rightarrow$ сохранение разрешено, вызывается `IDataService.Add()` и возврат назад.
3. **Изоляция диалога подтверждения при удалении (`MainViewModel.DeleteReadingCommand`):**
   * Пользователь нажал «Нет» (мок `IDialogService.Confirm` возвращает `false`) $\rightarrow$ запись не удаляется (`IDataService.Delete` не вызывается).
   * Пользователь нажал «Да» (мок `IDialogService.Confirm` возвращает `true`) $\rightarrow$ запись корректно удаляется из БД и коллекции.
