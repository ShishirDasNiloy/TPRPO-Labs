// Лабораторная работа №4: подсказка в экранной таблице
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Lab4_Prompt;

// --- НАЧАЛО ЛОГИКИ

// Строка подсказки
public class Names
{
    public string Name { get; set; } = "";
}

// Правила подсказки без окна
public static class PromptLogic
{
    private static readonly StringComparer Order = StringComparer.InvariantCultureIgnoreCase;

    // Упорядочить по возрастанию
    public static List<Names> Sorted(IEnumerable<Names> list) =>
        list.OrderBy(item => item.Name, Order).ToList();

    // Добавить строку, если её нет
    public static bool TryAdd(List<Names> list, string? text)
    {
        string value = (text ?? "").Trim();
        if (value == "" || list.Any(item => Order.Equals(item.Name, value)))
            return false;

        list.Add(new Names { Name = value });
        List<Names> sorted = Sorted(list);
        list.Clear();
        list.AddRange(sorted);
        return true;
    }

    // Номер первой строки, которая >= введённой; -1, если нет
    public static int FindIndex(IReadOnlyList<Names> sorted, string? typed)
    {
        if (string.IsNullOrEmpty(typed)) return -1;

        for (int i = 0; i < sorted.Count; i++)
            if (Order.Compare(sorted[i].Name, typed) >= 0) return i;

        return -1;
    }

    // Шаг стрелкой без выхода за края
    public static int Move(int index, int step, int count) =>
        count == 0 ? -1 : index < 0 ? (step < 0 ? count - 1 : 0) : Math.Clamp(index + step, 0, count - 1);
}

// --- КОНЕЦ ЛОГИКИ

// Строка редактируемой таблицы
public class TableRow : INotifyPropertyChanged
{
    private string _nn = "", _title = "";
    private string? _kind;

    public event PropertyChangedEventHandler? PropertyChanged;

    // Значения выпадающего списка
    public string[] Kinds { get; } = { "Зверь", "Птица", "Рыба", "Гад" };

    public string NN { get => _nn; set => Set(ref _nn, value, nameof(NN)); }
    public string Title { get => _title; set => Set(ref _title, value, nameof(Title)); }
    public string? Kind { get => _kind; set => Set(ref _kind, value, nameof(Kind)); }

    // Значение по номеру столбца
    public void SetCell(int column, string value)
    {
        if (column == 1) Title = value;
    }

    private void Set<T>(ref T field, T value, string name)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

// «Универсальная» подсказка для любого текстового столбца
class Prompt
{
    private readonly DataGrid _table;    // редактируемая таблица
    private readonly DataGrid _prompt;   // таблица-подсказка
    private readonly Canvas _layer;      // слой подсказки
    private readonly TextBlock _status;
    private readonly Func<bool> _onlyFromPrompt;
    public event Action? ListChanged;

    private TextBox? _txt;               // поле редактирования
    private TableRow? _row;              // текущая строка
    private int _column;                 // текущий столбец
    private bool _arrows;                // выбирали стрелками?
    private bool _keepOpen;              // не закрывать после Enter

    // Своя подсказка у каждого столбца
    private readonly Dictionary<int, List<Names>> _lists;

    public Prompt(DataGrid table, DataGrid prompt, Canvas layer, TextBlock status,
                  List<Names> names, Func<bool> onlyFromPrompt)
    {
        _table = table;
        _prompt = prompt;
        _layer = layer;
        _status = status;
        _onlyFromPrompt = onlyFromPrompt;
        _lists = new Dictionary<int, List<Names>>
        {
            [1] = names
        };

        // ЛКМ по подсказке
        _prompt.AddHandler(InputElement.PointerPressedEvent,
                           prompt_CellMouseClick, RoutingStrategies.Tunnel);
        _layer.SizeChanged += (_, _) => { if (_txt != null) AdjustPrompt(); };
    }

    public bool HasPrompt(int column) => _lists.ContainsKey(column);

    // Открыть подсказку под ячейкой
    public void OpenPrompt(TextBox txt, TableRow row, int column)
    {
        ClosePrompt();
        _txt = txt;
        _row = row;
        _column = column;
        _arrows = false;

        txt.IsReadOnly = _onlyFromPrompt();
        txt.AddHandler(InputElement.KeyDownEvent, Spec_PreKeyDown, RoutingStrategies.Tunnel);
        txt.TextChanged += Spec_TextChanged;

        Refresh();
        _prompt.IsVisible = true;
        _status.Text = "Подсказка открыта.";
        Dispatcher.UIThread.Post(AdjustPrompt, DispatcherPriority.Background);
    }

    // Скрыть подсказку
    public void ClosePrompt()
    {
        Detach();
        _prompt.IsVisible = false;
        _row = null;
    }

    // Ячейка закончила редактирование
    public void EditEnded()
    {
        if (_keepOpen) Detach();
        else ClosePrompt();
    }

    private void Detach()
    {
        if (_txt == null) return;
        _txt.RemoveHandler(InputElement.KeyDownEvent, Spec_PreKeyDown);
        _txt.TextChanged -= Spec_TextChanged;
        _txt.IsReadOnly = false;
        _txt = null;
    }

    private void Refresh()
    {
        _prompt.ItemsSource = PromptLogic.Sorted(_lists[_column]);
        _prompt.SelectedIndex = -1;
    }

    // Поставить подсказку под ячейкой
    private void AdjustPrompt()
    {
        if (_txt == null) return;
        Point? point = _txt.TranslatePoint(new Point(0, _txt.Bounds.Height + 2), _layer);
        if (point == null) return;

        double width = Math.Min(Math.Max(_txt.Bounds.Width, 180), Math.Max(1, _layer.Bounds.Width));
        double height = Math.Min(192, Math.Max(32, (_prompt.ItemsSource as List<Names>)?.Count * 32 ?? 32));
        _prompt.Width = width;
        _prompt.Height = height;
        double top = point.Value.Y;
        if (top + height > _layer.Bounds.Height)
            top = point.Value.Y - _txt.Bounds.Height - height - 4;
        Canvas.SetLeft(_prompt, Math.Clamp(point.Value.X, 0, Math.Max(0, _layer.Bounds.Width - width)));
        Canvas.SetTop(_prompt, Math.Clamp(top, 0, Math.Max(0, _layer.Bounds.Height - height)));
    }

    private void Select(int index)
    {
        _prompt.SelectedIndex = index;
        if (index >= 0) _prompt.ScrollIntoView(_prompt.SelectedItem, null);
    }

    // Ввод литер двигает выделение
    private void Spec_TextChanged(object? sender, TextChangedEventArgs e)
    {
        _arrows = false;
        var items = (List<Names>)_prompt.ItemsSource!;
        Select(PromptLogic.FindIndex(items, _txt?.Text));
    }

    // Клавиши: стрелки, Enter, Escape
    private void Spec_PreKeyDown(object? sender, KeyEventArgs e)
    {
        var items = (List<Names>)_prompt.ItemsSource!;
        switch (e.Key)
        {
            case Key.Down:
            case Key.Up:
                int step = e.Key == Key.Down ? 1 : -1;
                Select(PromptLogic.Move(_prompt.SelectedIndex, step, items.Count));
                _arrows = items.Count > 0;
                e.Handled = true;
                break;

            case Key.Delete:
                // Удаление выбранной подсказки, а не текста ячейки
                if (_prompt.IsVisible && _arrows && _prompt.SelectedItem is Names selected)
                {
                    e.Handled = true;
                    int index = _prompt.SelectedIndex;
                    _lists[_column].Remove(selected);
                    ListChanged?.Invoke();
                    Refresh();
                    int count = _lists[_column].Count;
                    Select(count == 0 ? -1 : Math.Min(index, count - 1));
                    _arrows = count > 0;
                    AdjustPrompt();
                    _status.Text = $"Удалено из списка: {selected.Name}";
                }
                break;

            case Key.Enter:
                e.Handled = true;
                if ((_arrows || _onlyFromPrompt() || e.KeyModifiers.HasFlag(KeyModifiers.Alt)) && _prompt.SelectedItem is Names chosen)
                    TakeFromPrompt(chosen);            // из подсказки
                else if (_onlyFromPrompt())
                    FinishEdit(keepOpen: false);
                else if (string.IsNullOrWhiteSpace(_txt!.Text))
                    FinishEdit(keepOpen: true);        // сценарий 5
                else
                    StoreNewCellValue();               // сценарий 7
                break;

            case Key.Escape:                           // сценарии 6, 8
                e.Handled = true;
                FinishEdit(keepOpen: false);
                break;
        }
    }

    // Строка из ячейки идёт в подсказку; ячейка остаётся в редактировании
    private void StoreNewCellValue()
    {
        if (_onlyFromPrompt()) return;
        bool added = PromptLogic.TryAdd(_lists[_column], _txt!.Text);
        if (added) ListChanged?.Invoke();
        Refresh();
        Select(PromptLogic.FindIndex((List<Names>)_prompt.ItemsSource!, _txt.Text?.Trim()));

        AdjustPrompt();
        _txt.SelectionStart = _txt.SelectionEnd = _txt.CaretIndex = _txt.Text!.Length;
        _status.Text = added
            ? "Добавлено в подсказку."
            : "Уже есть в подсказке.";
    }

    private void FinishEdit(bool keepOpen)
    {
        _keepOpen = keepOpen;
        _table.CommitEdit(DataGridEditingUnit.Row, true);
        _keepOpen = false;
        if (!keepOpen) ClosePrompt();
        _table.Focus();
    }

    // Строка подсказки идёт в ячейку
    private void TakeFromPrompt(Names item)
    {
        if (_txt != null) _txt.Text = item.Name;
        _row?.SetCell(_column, item.Name);
        FinishEdit(keepOpen: false);
        _status.Text = "Записано из подсказки.";
    }

    private void prompt_CellMouseClick(object? sender, PointerPressedEventArgs e)
    {
        if (_txt == null || _row == null) return;
        if (!e.GetCurrentPoint(_prompt).Properties.IsLeftButtonPressed) return;

        var row = (e.Source as Visual)?.FindAncestorOfType<DataGridRow>(true);
        if (row?.DataContext is Names item)
        {
            e.Handled = true;
            TakeFromPrompt(item);
        }
    }
}

public partial class Form1 : Window
{
    // Список строк подсказки
    public static List<Names> vns = new();

    private readonly Prompt _helper;
    private readonly ObservableCollection<TableRow> _rows = new();
    private bool _sortedMenuList;
    private string? _firstText;          // первая литера

    public Form1()
    {
        InitializeComponent();

        // Пять пустых строк таблицы
        for (int i = 0; i < 5; i++) _rows.Add(new TableRow());
        dataGridView2.ItemsSource = _rows;
        RenumberRows();
        addRowButton.Click += AddRow;
        deleteRowButton.Click += DeleteRow;

        _helper = new Prompt(dataGridView2, dgwNamesPrompt, promptLayer,
                             toolStripStatusLabel2, vns,
                             () => onlyFromPrompt.IsChecked == true);
        _helper.ListChanged += RefreshMenuList;

        // Аналоги CellBeginEdit, EditingControlShowing, CellEndEdit
        menuListGrid.AddHandler(InputElement.KeyDownEvent, MenuListKeyDown, RoutingStrategies.Tunnel);
        dataGridView2.CellEditEnded += (_, _) => RefreshMenuList();
        dataGridView2.BeginningEdit += dataGridView2_CellBeginEdit;
        dataGridView2.PreparingCellForEdit += dataGridView2_EditingControlShowing;
        dataGridView2.CellEditEnded += dataGridView2_CellEndEdit;
        dataGridView2.AddHandler(InputElement.TextInputEvent,
                                 dataGridView2_TextInput, RoutingStrategies.Tunnel);
    }

    // Добавление и удаление строк
    private void RenumberRows()
    {
        for (int i = 0; i < _rows.Count; i++)
            _rows[i].NN = (i + 1).ToString();
    }

    private void AddRow(object? sender, RoutedEventArgs e)
    {
        if (!dataGridView2.CommitEdit()) return;
        _helper.ClosePrompt();
        var row = new TableRow();
        _rows.Add(row);
        RenumberRows();
        dataGridView2.SelectedItem = row;
        dataGridView2.ScrollIntoView(row, null);
        toolStripStatusLabel2.Text = $"Строка добавлена. Всего строк: {_rows.Count}";
    }

    private void DeleteRow(object? sender, RoutedEventArgs e)
    {
        if (dataGridView2.SelectedItem is not TableRow row)
        {
            toolStripStatusLabel2.Text = "Выберите строку для удаления.";
            return;
        }
        if (!dataGridView2.CommitEdit()) return;
        _helper.ClosePrompt();
        _rows.Remove(row);
        RenumberRows();
        toolStripStatusLabel2.Text = $"Строка удалена. Всего строк: {_rows.Count}";
    }

    private void создатьСписокToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        // TryAdd не создаёт повторов
        var start = new List<string> { "Argon", "Xenon", "Cripton" };
        foreach (string name in start)
            if (!vns.Any(item => StringComparer.InvariantCultureIgnoreCase.Equals(item.Name, name)))
                vns.Add(new Names { Name = name });

        RefreshMenuList();
        toolStripStatusLabel2.Text = $"Список создан: {vns.Count}";
    }

    private void подключитьСписокToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        ShowList_ПоказатьСписок(false);
        toolStripStatusLabel2.Text = "Список подключён.";
    }

    private void упорядочитьToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        ShowList_ПоказатьСписок(true);
        toolStripStatusLabel2.Text = "Список упорядочен.";
    }

    // Показать список отдельно от основной таблицы
    private void ShowList_ПоказатьСписок(bool sorted)
    {
        dataGridView2.CommitEdit();
        _helper.ClosePrompt();
        _sortedMenuList = sorted;
        listPanel.IsVisible = true;
        RefreshMenuList();
        menuListGrid.Focus();
    }

    private void RefreshMenuList()
    {
        if (!listPanel.IsVisible) return;
        menuListGrid.ItemsSource = _sortedMenuList ? PromptLogic.Sorted(vns) : vns.ToList();
    }

    // Удаление выбранного элемента отдельного списка
    private void MenuListKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Delete || menuListGrid.SelectedItem is not Names item) return;
        e.Handled = true;
        int index = menuListGrid.SelectedIndex;
        vns.Remove(item);
        RefreshMenuList();
        menuListGrid.SelectedIndex = vns.Count == 0 ? -1 : Math.Min(index, vns.Count - 1);
        toolStripStatusLabel2.Text = $"Удалено из списка: {item.Name}";
    }

    private void dataGridView2_CellBeginEdit(object? sender, DataGridBeginningEditEventArgs e)
    {
        _helper.ClosePrompt();
    }

    private void dataGridView2_EditingControlShowing(object? sender,
        DataGridPreparingCellForEditEventArgs e)
    {
        int column = e.Column.DisplayIndex;
        if (!_helper.HasPrompt(column) || e.EditingElement is not TextBox txt) return;
        if (e.Row.DataContext is not TableRow row) return;

        _helper.OpenPrompt(txt, row, column);

        string? first = _firstText;
        _firstText = null;
        Dispatcher.UIThread.Post(() =>
        {
            txt.Focus();
            if (first != null && !txt.IsReadOnly)
            {
                txt.Text = first;                 // сценарий 1
                txt.CaretIndex = first.Length;
            }
            else if (string.IsNullOrEmpty(txt.Text))
                txt.CaretIndex = 0;               // сценарий 2
        });
    }

    private void dataGridView2_CellEndEdit(object? sender, DataGridCellEditEndedEventArgs e)
    {
        _helper.EditEnded();
    }

    // Литера в выделенной ячейке начинает редактирование
    private void dataGridView2_TextInput(object? sender, TextInputEventArgs e)
    {
        if (e.Source is TextBox || string.IsNullOrEmpty(e.Text)) return;
        if (dataGridView2.CurrentColumn is not { } column) return;
        if (!_helper.HasPrompt(column.DisplayIndex)) return;

        _firstText = e.Text;
        e.Handled = dataGridView2.BeginEdit();
        if (!e.Handled) _firstText = null;
    }
}
