using System.Globalization;

namespace CalculatorWinForms;

/// <summary>
/// Главная форма калькулятора: дисплей, кнопки, история, сохранение/загрузка
/// и дополнительные настройки (цветовая схема и размер шрифта).
/// </summary>
public sealed class Form1 : Form
{
    private readonly CalculatorEngine _engine = new();
    private readonly List<string> _history = new();
    private readonly List<Button> _buttons = new();

    private readonly TableLayoutPanel _root = new();
    private readonly Panel _pnlCalculator = new();
    private readonly Panel _pnlHistory = new();
    private readonly TableLayoutPanel _grid = new();
    private readonly TextBox _txtDisplay = new();
    private readonly Label _lblExpression = new();
    private readonly Label _lblHistoryTitle = new();
    private readonly Label _lblTheme = new();
    private readonly Label _lblFont = new();
    private readonly ListBox _lstHistory = new();
    private readonly ComboBox _cmbTheme = new();
    private readonly ComboBox _cmbFont = new();

    public Form1()
    {
        InitializeComponent();
        _engine.Clear();
        UpdateUi();
        ApplyTheme("Светлая");
        ApplyFontSize(14);
    }

    private sealed record Palette(
        Color FormBack,
        Color PanelBack,
        Color DisplayBack,
        Color DisplayFore,
        Color DigitBack,
        Color DigitFore,
        Color OpBack,
        Color OpFore,
        Color EqualBack,
        Color EqualFore,
        Color ClearBack,
        Color ClearFore,
        Color NeutralBack,
        Color NeutralFore,
        Color ListBack,
        Color ListFore,
        Color LabelFore);

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "Калькулятор — практика 09.03.03";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(920, 780);
        MinimumSize = new Size(860, 700);
        Font = new Font("Segoe UI", 11F);
        KeyPreview = true;

        _root.Dock = DockStyle.Fill;
        _root.ColumnCount = 2;
        _root.RowCount = 1;
        _root.Padding = new Padding(12);
        _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _pnlCalculator.Dock = DockStyle.Fill;
        _pnlCalculator.Padding = new Padding(8);
        _pnlHistory.Dock = DockStyle.Fill;
        _pnlHistory.Padding = new Padding(8);

        _root.Controls.Add(_pnlCalculator, 0, 0);
        _root.Controls.Add(_pnlHistory, 1, 0);

        // Левая часть: выражение, дисплей, клавиатура.
        var calcLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        calcLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        calcLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        calcLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        _lblExpression.Dock = DockStyle.Fill;
        _lblExpression.AutoSize = false;
        _lblExpression.TextAlign = ContentAlignment.MiddleRight;
        _lblExpression.Text = string.Empty;

        _txtDisplay.Dock = DockStyle.Fill;
        _txtDisplay.ReadOnly = true;
        _txtDisplay.TextAlign = HorizontalAlignment.Right;
        _txtDisplay.BorderStyle = BorderStyle.FixedSingle;
        _txtDisplay.Text = "0";
        _txtDisplay.Name = "txtDisplay";
        _txtDisplay.AccessibleName = "Дисплей";
        _txtDisplay.TabStop = false;

        _grid.Dock = DockStyle.Fill;
        _grid.ColumnCount = 4;
        _grid.RowCount = 5;
        _grid.Padding = new Padding(0, 8, 0, 0);

        for (int i = 0; i < 4; i++)
        {
            _grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        for (int i = 0; i < 5; i++)
        {
            _grid.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        }

        calcLayout.Controls.Add(_lblExpression, 0, 0);
        calcLayout.Controls.Add(_txtDisplay, 0, 1);
        calcLayout.Controls.Add(_grid, 0, 2);
        _pnlCalculator.Controls.Add(calcLayout);

        AddCalcButton("C", "clear", 0, 0);
        AddCalcButton("←", "backspace", 1, 0);
        AddCalcButton("±", "sign", 2, 0);
        AddCalcButton("÷", "op", 3, 0);

        AddCalcButton("7", "digit", 0, 1);
        AddCalcButton("8", "digit", 1, 1);
        AddCalcButton("9", "digit", 2, 1);
        AddCalcButton("×", "op", 3, 1);

        AddCalcButton("4", "digit", 0, 2);
        AddCalcButton("5", "digit", 1, 2);
        AddCalcButton("6", "digit", 2, 2);
        AddCalcButton("−", "op", 3, 2);

        AddCalcButton("1", "digit", 0, 3);
        AddCalcButton("2", "digit", 1, 3);
        AddCalcButton("3", "digit", 2, 3);
        AddCalcButton("+", "op", 3, 3);

        Button zero = AddCalcButton("0", "digit", 0, 4);
        _grid.SetColumnSpan(zero, 2);
        AddCalcButton(".", "digit", 2, 4);
        AddCalcButton("=", "equals", 3, 4);

        // Правая часть: история и дополнительные настройки.
        var histLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7
        };
        histLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        histLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        histLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        histLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        histLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        histLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        histLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _lblHistoryTitle.Text = "История вычислений";
        _lblHistoryTitle.AutoSize = true;
        _lblHistoryTitle.Margin = new Padding(0, 0, 0, 6);

        _lstHistory.Dock = DockStyle.Fill;
        _lstHistory.IntegralHeight = false;
        _lstHistory.SelectionMode = SelectionMode.One;
        _lstHistory.Name = "lstHistory";
        _lstHistory.AccessibleName = "История вычислений";
        _lstHistory.Margin = new Padding(0, 0, 0, 8);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0, 0, 0, 8)
        };

        actions.Controls.Add(CreateActionButton("Сохранить", OnSaveClick));
        actions.Controls.Add(CreateActionButton("Загрузить", OnLoadClick));
        actions.Controls.Add(CreateActionButton("Очистить", OnClearHistoryClick));

        _lblTheme.Text = "Цветовая схема";
        _lblTheme.AutoSize = true;

        _cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTheme.FlatStyle = FlatStyle.Flat;
        _cmbTheme.Dock = DockStyle.Fill;
        _cmbTheme.Name = "cmbTheme";
        _cmbTheme.AccessibleName = "Цветовая схема";
        _cmbTheme.Margin = new Padding(0, 0, 0, 6);
        _cmbTheme.Items.AddRange(new object[] { "Светлая", "Тёмная", "Синяя" });

        _lblFont.Text = "Размер шрифта";
        _lblFont.AutoSize = true;

        _cmbFont.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbFont.FlatStyle = FlatStyle.Flat;
        _cmbFont.Dock = DockStyle.Fill;
        _cmbFont.Name = "cmbFont";
        _cmbFont.AccessibleName = "Размер шрифта";
        _cmbFont.Items.AddRange(new object[] { "14", "18", "22" });

        histLayout.Controls.Add(_lblHistoryTitle, 0, 0);
        histLayout.Controls.Add(_lstHistory, 0, 1);
        histLayout.Controls.Add(actions, 0, 2);
        histLayout.Controls.Add(_lblTheme, 0, 3);
        histLayout.Controls.Add(_cmbTheme, 0, 4);
        histLayout.Controls.Add(_lblFont, 0, 5);
        histLayout.Controls.Add(_cmbFont, 0, 6);

        _pnlHistory.Controls.Add(histLayout);
        Controls.Add(_root);

        _cmbTheme.SelectedIndexChanged += (_, _) =>
            ApplyTheme(_cmbTheme.SelectedItem?.ToString() ?? "Светлая");

        _cmbFont.SelectedIndexChanged += (_, _) =>
        {
            if (int.TryParse(_cmbFont.SelectedItem?.ToString(), out int size))
            {
                ApplyFontSize(size);
            }
        };

        KeyDown += Form1_KeyDown;

        _cmbTheme.SelectedIndex = 0;
        _cmbFont.SelectedIndex = 0;

        ResumeLayout(false);
        PerformLayout();
    }

    private Button AddCalcButton(string text, string tag, int column, int row)
    {
        var button = new Button
        {
            Text = text,
            Tag = tag,
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            FlatStyle = FlatStyle.Flat,
            TabStop = false,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;

        button.Click += tag switch
        {
            "digit" => OnDigitClick,
            "op" => OnOperationClick,
            "equals" => OnEqualsClick,
            "clear" => OnClearClick,
            "backspace" => OnBackspaceClick,
            "sign" => OnSignClick,
            _ => throw new InvalidOperationException($"Неизвестный тип кнопки: {tag}")
        };

        _grid.Controls.Add(button, column, row);
        _buttons.Add(button);
        return button;
    }

    private Button CreateActionButton(string text, EventHandler handler)
    {
        var button = new Button
        {
            Text = text,
            Tag = "action",
            AutoSize = true,
            FlatStyle = FlatStyle.Flat,
            Padding = new Padding(8, 4, 8, 4),
            Margin = new Padding(0, 0, 6, 4),
            TabStop = false,
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += handler;
        _buttons.Add(button);
        return button;
    }

    private void OnDigitClick(object? sender, EventArgs e)
    {
        if (sender is Button { Text.Length: > 0 } button)
        {
            _engine.InputDigit(button.Text[0]);
            UpdateUi();
        }
    }

    private void OnOperationClick(object? sender, EventArgs e)
    {
        if (sender is not Button button)
        {
            return;
        }

        BinaryOperation operation = button.Text switch
        {
            "+" => BinaryOperation.Add,
            "−" => BinaryOperation.Subtract,
            "×" => BinaryOperation.Multiply,
            "÷" => BinaryOperation.Divide,
            _ => BinaryOperation.None
        };

        _engine.SetOperation(operation);
        UpdateUi();
    }

    private void OnEqualsClick(object? sender, EventArgs e)
    {
        _engine.Evaluate();

        if (_engine.LastCompletedExpression is { Length: > 0 } expression)
        {
            _history.Add(expression);
            _lstHistory.Items.Add(expression);
            _lstHistory.TopIndex = _lstHistory.Items.Count - 1;
        }

        UpdateUi();
    }

    private void OnClearClick(object? sender, EventArgs e)
    {
        _engine.Clear();
        UpdateUi();
    }

    private void OnBackspaceClick(object? sender, EventArgs e)
    {
        _engine.Backspace();
        UpdateUi();
    }

    private void OnSignClick(object? sender, EventArgs e)
    {
        _engine.ToggleSign();
        UpdateUi();
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        try
        {
            HistoryStorage.Save(HistoryStorage.DefaultPath, _history);
            MessageBox.Show(
                this,
                $"Сохранено записей: {_history.Count}\n\nФайл: {HistoryStorage.DefaultPath}",
                "Сохранение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(
                this,
                "Не удалось сохранить историю: " + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void OnLoadClick(object? sender, EventArgs e)
    {
        try
        {
            List<string> lines = HistoryStorage.Load(HistoryStorage.DefaultPath);

            if (lines.Count == 0)
            {
                MessageBox.Show(
                    this,
                    $"Сохранённая история не найдена.\n\nОжидаемый файл: {HistoryStorage.DefaultPath}",
                    "Загрузка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            _history.Clear();
            _history.AddRange(lines);
            RefreshHistoryList();

            string last = lines[^1];
            int separatorIndex = last.LastIndexOf("= ", StringComparison.Ordinal);

            if (separatorIndex >= 0)
            {
                string resultText = last[(separatorIndex + 2)..].Trim();

                if (decimal.TryParse(
                        resultText,
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out decimal value))
                {
                    _engine.SetValue(value);
                }
            }

            UpdateUi();

            MessageBox.Show(
                this,
                $"Загружено записей: {lines.Count}.\nПоследний результат выведен на дисплей.",
                "Загрузка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(
                this,
                "Не удалось загрузить историю: " + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void OnClearHistoryClick(object? sender, EventArgs e)
    {
        if (MessageBox.Show(
                this,
                "Очистить историю вычислений?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        _history.Clear();
        _lstHistory.Items.Clear();
    }

    private void RefreshHistoryList()
    {
        _lstHistory.BeginUpdate();

        try
        {
            _lstHistory.Items.Clear();

            foreach (string line in _history)
            {
                _lstHistory.Items.Add(line);
            }

            if (_lstHistory.Items.Count > 0)
            {
                _lstHistory.TopIndex = _lstHistory.Items.Count - 1;
            }
        }
        finally
        {
            _lstHistory.EndUpdate();
        }
    }

    private void UpdateUi()
    {
        _txtDisplay.Text = _engine.Display;
        _lblExpression.Text = _engine.Expression;
    }

    private void ApplyTheme(string name)
    {
        Palette palette = name switch
        {
            "Тёмная" => new Palette(
                FormBack: Color.FromArgb(30, 31, 38),
                PanelBack: Color.FromArgb(43, 45, 54),
                DisplayBack: Color.FromArgb(18, 19, 26),
                DisplayFore: Color.FromArgb(238, 240, 245),
                DigitBack: Color.FromArgb(58, 61, 74),
                DigitFore: Color.FromArgb(240, 242, 247),
                OpBack: Color.FromArgb(233, 162, 59),
                OpFore: Color.FromArgb(25, 20, 5),
                EqualBack: Color.FromArgb(58, 175, 169),
                EqualFore: Color.White,
                ClearBack: Color.FromArgb(217, 83, 79),
                ClearFore: Color.White,
                NeutralBack: Color.FromArgb(78, 82, 98),
                NeutralFore: Color.FromArgb(235, 238, 245),
                ListBack: Color.FromArgb(30, 31, 38),
                ListFore: Color.FromArgb(230, 234, 240),
                LabelFore: Color.FromArgb(225, 228, 235)),
            "Синяя" => new Palette(
                FormBack: Color.FromArgb(232, 241, 251),
                PanelBack: Color.White,
                DisplayBack: Color.White,
                DisplayFore: Color.FromArgb(16, 42, 67),
                DigitBack: Color.FromArgb(214, 231, 255),
                DigitFore: Color.FromArgb(16, 42, 67),
                OpBack: Color.FromArgb(74, 144, 226),
                OpFore: Color.White,
                EqualBack: Color.FromArgb(31, 111, 235),
                EqualFore: Color.White,
                ClearBack: Color.FromArgb(242, 153, 74),
                ClearFore: Color.FromArgb(40, 20, 0),
                NeutralBack: Color.FromArgb(191, 219, 254),
                NeutralFore: Color.FromArgb(16, 42, 67),
                ListBack: Color.FromArgb(248, 251, 255),
                ListFore: Color.FromArgb(16, 42, 67),
                LabelFore: Color.FromArgb(16, 42, 67)),
            _ => new Palette(
                FormBack: Color.FromArgb(245, 246, 250),
                PanelBack: Color.White,
                DisplayBack: Color.White,
                DisplayFore: Color.FromArgb(24, 32, 48),
                DigitBack: Color.FromArgb(236, 239, 246),
                DigitFore: Color.FromArgb(24, 32, 48),
                OpBack: Color.FromArgb(255, 209, 102),
                OpFore: Color.FromArgb(60, 45, 0),
                EqualBack: Color.FromArgb(42, 157, 143),
                EqualFore: Color.White,
                ClearBack: Color.FromArgb(231, 111, 81),
                ClearFore: Color.White,
                NeutralBack: Color.FromArgb(226, 232, 240),
                NeutralFore: Color.FromArgb(30, 41, 59),
                ListBack: Color.FromArgb(250, 251, 253),
                ListFore: Color.FromArgb(20, 28, 40),
                LabelFore: Color.FromArgb(20, 28, 40))
        };

        BackColor = palette.FormBack;
        _root.BackColor = palette.FormBack;
        _pnlCalculator.BackColor = palette.PanelBack;
        _pnlHistory.BackColor = palette.PanelBack;

        _txtDisplay.BackColor = palette.DisplayBack;
        _txtDisplay.ForeColor = palette.DisplayFore;

        _lblExpression.BackColor = palette.PanelBack;
        _lblExpression.ForeColor = palette.LabelFore;

        _lblHistoryTitle.BackColor = palette.PanelBack;
        _lblHistoryTitle.ForeColor = palette.LabelFore;

        _lblTheme.BackColor = palette.PanelBack;
        _lblTheme.ForeColor = palette.LabelFore;

        _lblFont.BackColor = palette.PanelBack;
        _lblFont.ForeColor = palette.LabelFore;

        _lstHistory.BackColor = palette.ListBack;
        _lstHistory.ForeColor = palette.ListFore;

        _cmbTheme.BackColor = palette.DisplayBack;
        _cmbTheme.ForeColor = palette.DisplayFore;

        _cmbFont.BackColor = palette.DisplayBack;
        _cmbFont.ForeColor = palette.DisplayFore;

        foreach (Button button in _buttons)
        {
            (Color back, Color fore) = button.Tag switch
            {
                "digit" => (palette.DigitBack, palette.DigitFore),
                "op" => (palette.OpBack, palette.OpFore),
                "equals" => (palette.EqualBack, palette.EqualFore),
                "clear" => (palette.ClearBack, palette.ClearFore),
                _ => (palette.NeutralBack, palette.NeutralFore)
            };

            button.BackColor = back;
            button.ForeColor = fore;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(back, 0.15f);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(back, 0.08f);
        }
    }

    private void ApplyFontSize(int size)
    {
        _txtDisplay.Font = new Font("Segoe UI Semibold", size + 8F, FontStyle.Bold);
        _lblExpression.Font = new Font("Segoe UI", Math.Max(9F, size - 2F));

        _lblHistoryTitle.Font = new Font("Segoe UI Semibold", Math.Max(9F, size - 2F), FontStyle.Bold);
        _lstHistory.Font = new Font("Segoe UI", Math.Max(9F, size - 2F));

        // Служебные подписи и списки выбора оставляем компактными, чтобы они
        // не обрезались при максимальном размере шрифта.
        _lblTheme.Font = new Font("Segoe UI", 10F);
        _lblFont.Font = new Font("Segoe UI", 10F);
        _cmbTheme.Font = new Font("Segoe UI", 11F);
        _cmbFont.Font = new Font("Segoe UI", 11F);

        foreach (Button button in _buttons)
        {
            float fontSize = button.Tag as string == "action"
                ? 10F
                : Math.Max(9F, size - 2F);

            button.Font = new Font("Segoe UI Semibold", fontSize, FontStyle.Bold);
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Enter и Escape обрабатываем до кнопок, иначе нажатие Enter «нажимает»
        // последнюю кнопку, получившую фокус, вместо выполнения вычисления.
        if (keyData == Keys.Enter)
        {
            if (ActiveControl is ComboBox { DroppedDown: true })
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            OnEqualsClick(this, EventArgs.Empty);
            return true;
        }

        if (keyData == Keys.Escape)
        {
            if (ActiveControl is ComboBox { DroppedDown: true })
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            _engine.Clear();
            UpdateUi();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        // Когда раскрыт список выбора схемы/шрифта, клавиши должны обрабатываться самим списком.
        if (ActiveControl is ComboBox { DroppedDown: true })
        {
            return;
        }

        if ((int)e.KeyCode >= (int)Keys.D0 && (int)e.KeyCode <= (int)Keys.D9)
        {
            _engine.InputDigit((char)('0' + ((int)e.KeyCode - (int)Keys.D0)));
            UpdateUi();
            e.SuppressKeyPress = true;
            return;
        }

        if ((int)e.KeyCode >= (int)Keys.NumPad0 && (int)e.KeyCode <= (int)Keys.NumPad9)
        {
            _engine.InputDigit((char)('0' + ((int)e.KeyCode - (int)Keys.NumPad0)));
            UpdateUi();
            e.SuppressKeyPress = true;
            return;
        }

        switch (e.KeyCode)
        {
            case Keys.Decimal:
            case Keys.OemPeriod:
            case Keys.Oemcomma:
                _engine.InputDecimalPoint();
                UpdateUi();
                e.SuppressKeyPress = true;
                break;

            case Keys.Add:
                _engine.SetOperation(BinaryOperation.Add);
                UpdateUi();
                e.SuppressKeyPress = true;
                break;

            case Keys.Oemplus:
                if (e.Shift)
                {
                    _engine.SetOperation(BinaryOperation.Add);
                    UpdateUi();
                }
                else
                {
                    OnEqualsClick(this, EventArgs.Empty);
                }

                e.SuppressKeyPress = true;
                break;

            case Keys.Subtract:
            case Keys.OemMinus:
                _engine.SetOperation(BinaryOperation.Subtract);
                UpdateUi();
                e.SuppressKeyPress = true;
                break;

            case Keys.Multiply:
                _engine.SetOperation(BinaryOperation.Multiply);
                UpdateUi();
                e.SuppressKeyPress = true;
                break;

            case Keys.Divide:
                _engine.SetOperation(BinaryOperation.Divide);
                UpdateUi();
                e.SuppressKeyPress = true;
                break;

            case Keys.Enter:
                OnEqualsClick(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
                break;

            case Keys.Back:
                _engine.Backspace();
                UpdateUi();
                e.SuppressKeyPress = true;
                break;

            case Keys.Escape:
                _engine.Clear();
                UpdateUi();
                e.SuppressKeyPress = true;
                break;

            case Keys.Space:
                e.SuppressKeyPress = true;
                break;
        }
    }
}
