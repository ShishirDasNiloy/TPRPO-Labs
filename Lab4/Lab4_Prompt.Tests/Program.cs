// Тестирование логики подсказки
using System;
using System.Collections.Generic;
using System.Linq;
using Lab4_Prompt;

int passed = 0;
int failed = 0;

// Выполнение отдельного теста
void Test(string name, Func<bool> check)
{
    bool ok;

    try
    {
        ok = check();
    }
    catch (Exception ex)
    {
        ok = false;
        Console.WriteLine($"Исключение: {ex.Message}");
    }

    if (ok)
        passed++;
    else
        failed++;

    Console.WriteLine(
        $"{(ok ? "[УСПЕХ]" : "[ОШИБКА]")} {name}");
}

// Создание списка подсказок
List<Names> Make(params string[] values) =>
    values.Select(v => new Names { Name = v }).ToList();

// Преобразование списка в строку
string Text(IEnumerable<Names> list) =>
    string.Join(",", list.Select(n => n.Name));

var sorted = Make("Argon", "Cripton", "Xenon");

Console.WriteLine("========================================");
Console.WriteLine("Лабораторная работа №4");
Console.WriteLine("Тестирование логики подсказки");
Console.WriteLine("========================================");

// Тест 01. Сортировка списка
Test("T01. Сортировка списка", () =>
    Text(PromptLogic.Sorted(
        Make("Xenon", "Argon", "Cripton")))
        == "Argon,Cripton,Xenon");

// Тест 02. Добавление новой строки
Test("T02. Добавление новой строки", () =>
{
    var list = Make("Argon", "Xenon");

    return PromptLogic.TryAdd(list, " Neon ")
        && Text(list) == "Argon,Neon,Xenon";
});

// Тест 03. Проверка повторов
Test("T03. Запрет повторного добавления", () =>
{
    var list = Make("Argon");

    return !PromptLogic.TryAdd(list, "argon")
        && list.Count == 1;
});

// Тест 04. Проверка пустого ввода
Test("T04. Запрет добавления пустой строки", () =>
{
    var list = Make();

    return !PromptLogic.TryAdd(list, "   ")
        && !PromptLogic.TryAdd(list, null)
        && list.Count == 0;
});

// Тест 05. Поиск по первой букве
Test("T05. Ввод «C» выбирает Cripton", () =>
    PromptLogic.FindIndex(sorted, "c") == 1);

// Тест 06. Поиск следующей строки
Test("T06. Ввод «B» выбирает следующую строку", () =>
    PromptLogic.FindIndex(sorted, "B") == 1);

// Тест 07. Отсутствие подходящей строки
Test("T07. Подходящая строка отсутствует", () =>
    PromptLogic.FindIndex(sorted, "Z") == -1
    && PromptLogic.FindIndex(sorted, "") == -1);

// Тест 08. Навигация стрелками
Test("T08. Проверка границ навигации", () =>
    PromptLogic.Move(-1, 1, 3) == 0
    && PromptLogic.Move(2, 1, 3) == 2
    && PromptLogic.Move(0, -1, 3) == 0
    && PromptLogic.Move(-1, 1, 0) == -1);

// Тест 09. Работа с русскими строками
Test("T09. Поддержка русских строк", () =>
{
    var list = Make("Рыба", "Зверь");

    PromptLogic.TryAdd(list, "Птица");

    return Text(list) == "Зверь,Птица,Рыба"
        && PromptLogic.FindIndex(list, "п") == 1;
});

// Тест 10. Поиск в пустом списке
Test("T10. Поиск в пустом списке", () =>
    PromptLogic.FindIndex(Make(), "A") == -1);

// Тест 11. Полное совпадение строки
Test("T11. Полное совпадение строки", () =>
    PromptLogic.FindIndex(sorted, "Argon") == 0
    && PromptLogic.FindIndex(sorted, "Cripton") == 1
    && PromptLogic.FindIndex(sorted, "Xenon") == 2);

// Тест 12. Сортировка без изменения исходного списка
Test("T12. Сохранение исходного списка", () =>
{
    var list = Make("Xenon", "Argon", "Cripton");
    var result = PromptLogic.Sorted(list);

    return Text(result) == "Argon,Cripton,Xenon"
        && Text(list) == "Xenon,Argon,Cripton";
});

// Результаты тестирования
Console.WriteLine();
Console.WriteLine("========================================");
Console.WriteLine("РЕЗУЛЬТАТЫ ТЕСТИРОВАНИЯ");
Console.WriteLine("========================================");
Console.WriteLine($"Всего тестов:       {passed + failed}");
Console.WriteLine($"Успешно выполнено:  {passed}");
Console.WriteLine($"Ошибок:             {failed}");
Console.WriteLine("========================================");

Console.WriteLine(failed == 0
    ? "Все тесты успешно пройдены."
    : "Обнаружены ошибки.");

return failed == 0 ? 0 : 1;