# Лабораторная работа №4 | Laboratory Work №4

## Подсказка в экранной таблице | Dynamic Table Suggestions

![C#](https://img.shields.io/badge/C%23-239120?style=flat-square)
![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square)
![Avalonia](https://img.shields.io/badge/Avalonia-11.1.0-8B44AC?style=flat-square)
![Linux](https://img.shields.io/badge/Platform-Linux-FCC624?style=flat-square)

**Автор / Author:** Нилой (Niloy)

**Язык / Language:** [Русский](#русский) | [English](#english)

---

# Русский

## Цель работы

Разработка приложения для редактирования данных в экранной таблице с использованием динамически расширяемого списка подсказок.

Приложение реализовано на языке C# с использованием Avalonia UI вместо Windows Forms для обеспечения возможности работы в операционной системе Linux.

## Функциональные возможности

- Создание и подключение списка подсказок.
- Упорядочивание списка по алфавиту.
- Автоматический поиск подходящей подсказки при вводе текста.
- Динамическое добавление новых значений.
- Предотвращение добавления повторяющихся значений.
- Удаление подсказок клавишей Delete.
- Выбор подсказок с помощью мыши и клавиатуры.
- Режим заполнения таблицы только из списка подсказок.
- Добавление и удаление строк таблицы.
- Автоматическая нумерация строк.
- Выбор типа из выпадающего списка.
- Отображение списка подсказок в верхней правой части окна.
- Адаптивный графический интерфейс.
- Светлая тема и русскоязычный интерфейс.

## Структура таблицы

| Столбец | Назначение |
|---|---|
| NN | Автоматический порядковый номер |
| Название | Название объекта с динамической подсказкой |
| Тип | Выбор типа объекта из выпадающего списка |

Доступные типы: Зверь, Птица, Рыба, Гад.

## Главное меню

| Команда | Назначение |
|---|---|
| Создать список | Создание начального списка подсказок |
| Подключить список | Подключение и отображение списка подсказок |
| Упорядочить | Отображение списка в алфавитном порядке |

Начальный список содержит значения Argon, Xenon и Cripton.

## Управление с клавиатуры

| Клавиша | Действие |
|---|---|
| ↑ | Выбор предыдущей подсказки |
| ↓ | Выбор следующей подсказки |
| Enter | Добавление нового значения или принятие выбранной подсказки |
| Alt + Enter | Принятие выделенной подсказки |
| Delete | Удаление выбранной подсказки |
| Escape | Закрытие подсказки |

## Используемые технологии

- C#
- .NET 8.0
- Avalonia UI 11.1.0
- Avalonia DataGrid
- XAML
- Fluent Theme
- Git

## Системные требования

- Операционная система Linux.
- Установленный .NET SDK 8.0.
- Поддержка графического интерфейса Avalonia UI.

## Сборка и запуск

Восстановление зависимостей:

```bash
dotnet restore
```

Сборка проекта:

```bash
dotnet build
```

Запуск приложения из корневой папки:

```bash
dotnet run --project Lab4_Prompt
```

## Тестирование

Для проверки логики подсказок используется отдельный консольный проект `Lab4_Prompt.Tests`.

Предусмотрено 12 автоматизированных тестов.

| № | Проверяемая функция |
|---|---|
| T01 | Сортировка списка |
| T02 | Добавление новой строки |
| T03 | Запрет повторного добавления |
| T04 | Запрет добавления пустой строки |
| T05 | Поиск подсказки по первой букве |
| T06 | Поиск следующей подходящей строки |
| T07 | Отсутствие подходящей строки |
| T08 | Проверка границ навигации |
| T09 | Поддержка русских строк |
| T10 | Поиск в пустом списке |
| T11 | Полное совпадение строки |
| T12 | Сохранение исходного списка при сортировке |

Запуск автоматизированных тестов:

```bash
dotnet run --project Lab4_Prompt.Tests
```

Функции графического интерфейса проверяются вручную: добавление и удаление строк, автоматическая нумерация, удаление подсказок, управление мышью и клавиатурой, изменение размера окна.

## Ограничения

- Данные таблицы и список подсказок хранятся в оперативной памяти.
- После завершения работы приложения введённые данные не сохраняются.
- Динамическая подсказка используется в столбце «Название».

## Заключение

В рамках лабораторной работы разработано приложение для редактирования экранной таблицы с динамически расширяемым списком подсказок.

Реализованы поиск, сортировка, добавление и удаление подсказок, а также управление с помощью мыши и клавиатуры.

Дополнительно реализованы автоматическая нумерация строк, управление строками таблицы и адаптивный графический интерфейс.

---

# English

## Objective

The objective of this laboratory work is to develop an application for editing data in a visual table using a dynamically expandable suggestion list.

The application is developed in C# using Avalonia UI instead of Windows Forms to support the Linux operating system.

## Features

- Creation and connection of suggestion lists.
- Alphabetical sorting of suggestions.
- Automatic suggestion search while typing.
- Dynamic addition of new values.
- Duplicate value prevention.
- Suggestion removal using the Delete key.
- Mouse and keyboard suggestion selection.
- Suggestion-only input mode.
- Adding and deleting table rows.
- Automatic row numbering.
- Object type selection using a drop-down list.
- Suggestion list displayed in the upper-right section of the window.
- Responsive graphical user interface.
- Light theme and Russian-language interface.

## Table Structure

| Column | Description |
|---|---|
| NN | Automatic row number |
| Название (Name) | Object name with dynamic suggestions |
| Тип (Type) | Object type selection using a drop-down list |

Available object types: Animal, Bird, Fish and Reptile.

## Main Menu

| Command | Description |
|---|---|
| Создать список (Create list) | Creates the initial suggestion list |
| Подключить список (Connect list) | Connects and displays the suggestion list |
| Упорядочить (Sort) | Displays suggestions in alphabetical order |

The initial suggestion list contains Argon, Xenon and Cripton.

## Keyboard Controls

| Key | Action |
|---|---|
| ↑ | Select the previous suggestion |
| ↓ | Select the next suggestion |
| Enter | Add a new value or accept the selected suggestion |
| Alt + Enter | Accept the highlighted suggestion |
| Delete | Remove the selected suggestion |
| Escape | Close the suggestion list |

## Technologies Used

- C#
- .NET 8.0
- Avalonia UI 11.1.0
- Avalonia DataGrid
- XAML
- Fluent Theme
- Git

## System Requirements

- Linux operating system.
- .NET SDK 8.0.
- Graphical environment compatible with Avalonia UI.

## Build and Run

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the application from the root directory:

```bash
dotnet run --project Lab4_Prompt
```

## Testing

A separate console project, `Lab4_Prompt.Tests`, is used to verify the suggestion logic.

The project includes 12 automated test cases.

| ID | Tested Function |
|---|---|
| T01 | List sorting |
| T02 | Adding a new value |
| T03 | Duplicate prevention |
| T04 | Empty input prevention |
| T05 | Suggestion search by first letter |
| T06 | Finding the next matching value |
| T07 | No matching suggestion |
| T08 | Keyboard navigation boundaries |
| T09 | Russian text support |
| T10 | Searching an empty list |
| T11 | Exact string matching |
| T12 | Preserving the original list during sorting |

Run the automated tests:

```bash
dotnet run --project Lab4_Prompt.Tests
```

Graphical interface features are tested manually, including row addition and deletion, automatic numbering, suggestion removal, mouse and keyboard interaction, and window resizing.

## Limitations

- Table data and suggestions are stored in memory.
- Entered data is not preserved after closing the application.
- Dynamic suggestions are implemented in the Name column.

## Conclusion

This laboratory work implements a visual table editing application with a dynamically expandable suggestion system.

The application supports searching, sorting, adding and removing suggestions, along with mouse and keyboard navigation.

Additional features include automatic row numbering, table row management and a responsive graphical user interface.

---

# Структура проекта | Project Structure

```text
Lab4/
├── Lab4_Prompt/
│   ├── App.axaml
│   ├── App.axaml.cs
│   ├── Form1.axaml
│   ├── Form1.axaml.cs
│   ├── Program.cs
│   └── Lab4_Prompt.csproj
│
├── Lab4_Prompt.Tests/
│   ├── Program.cs
│   └── Lab4_Prompt.Tests.csproj
│
├── .gitignore
├── README.md
└── Lab4.sln
```

---

**Проект разработан в учебных целях.**

**This project was developed for educational purposes.**