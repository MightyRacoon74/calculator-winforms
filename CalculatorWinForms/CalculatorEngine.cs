using System.Globalization;

namespace CalculatorWinForms;

/// <summary>Арифметические операции калькулятора.</summary>
public enum BinaryOperation
{
    None,
    Add,
    Subtract,
    Multiply,
    Divide
}

/// <summary>
/// Вычислительное ядро калькулятора. Не зависит от Windows Forms,
/// поэтому его можно проверять отдельными тестами.
/// </summary>
public sealed class CalculatorEngine
{
    private const int MaxInputLength = 16;
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    private decimal? _lastResult;

    /// <summary>Накопленный результат предыдущей операции.</summary>
    public decimal? Accumulator { get; private set; }

    /// <summary>Текущее вводимое число или результат.</summary>
    public string CurrentInput { get; private set; } = "0";

    /// <summary>Отложенная операция, ожидающая второй операнд.</summary>
    public BinaryOperation PendingOperation { get; private set; } = BinaryOperation.None;

    /// <summary>Признак ошибочной ситуации (деление на ноль, переполнение и т. п.).</summary>
    public bool HasError { get; private set; }

    /// <summary>Текст ошибки для отображения пользователю.</summary>
    public string ErrorMessage { get; private set; } = string.Empty;

    /// <summary>Пользователь сейчас вводит число (а не смотрит на результат).</summary>
    public bool IsEnteringNumber { get; private set; }

    /// <summary>Строка с текущим выражением, например «2 + 3».</summary>
    public string Expression { get; private set; } = string.Empty;

    /// <summary>Последнее полностью вычисленное выражение (для истории).</summary>
    public string? LastCompletedExpression { get; private set; }

    /// <summary>Текст, который выводится на дисплей.</summary>
    public string Display => HasError ? ErrorMessage : CurrentInput;

    /// <summary>Полный сброс состояния (кнопка C).</summary>
    public void Clear()
    {
        Accumulator = null;
        CurrentInput = "0";
        PendingOperation = BinaryOperation.None;
        HasError = false;
        ErrorMessage = string.Empty;
        IsEnteringNumber = false;
        Expression = string.Empty;
        LastCompletedExpression = null;
        _lastResult = null;
    }

    /// <summary>Ввод цифры.</summary>
    public void InputDigit(char digit)
    {
        if (!char.IsAsciiDigit(digit))
        {
            return;
        }

        if (HasError)
        {
            Clear();
        }

        if (!IsEnteringNumber)
        {
            // После завершённого вычисления ввод новой цифры начинает новый пример.
            if (PendingOperation == BinaryOperation.None)
            {
                Accumulator = null;
                Expression = string.Empty;
            }

            CurrentInput = "0";
            IsEnteringNumber = true;
        }

        if (CurrentInput == "0")
        {
            CurrentInput = digit.ToString();
        }
        else if (CurrentInput.Length < MaxInputLength)
        {
            CurrentInput += digit;
        }
    }

    /// <summary>Ввод десятичной точки.</summary>
    public void InputDecimalPoint()
    {
        if (HasError)
        {
            Clear();
        }

        if (!IsEnteringNumber)
        {
            if (PendingOperation == BinaryOperation.None)
            {
                Accumulator = null;
                Expression = string.Empty;
            }

            CurrentInput = "0.";
            IsEnteringNumber = true;
            return;
        }

        if (!CurrentInput.Contains('.'))
        {
            CurrentInput += ".";
        }
    }

    /// <summary>Нажатие кнопки операции (+, −, ×, ÷).</summary>
    public void SetOperation(BinaryOperation operation)
    {
        if (HasError || operation == BinaryOperation.None)
        {
            return;
        }

        if (!TryGetCurrent(out decimal current))
        {
            return;
        }

        if (PendingOperation != BinaryOperation.None && IsEnteringNumber)
        {
            if (!TryApply(Accumulator ?? 0m, current, PendingOperation))
            {
                return;
            }

            current = _lastResult ?? current;
            Accumulator = current;
            CurrentInput = Format(current);
            IsEnteringNumber = false;
        }
        else if (Accumulator is null)
        {
            Accumulator = current;
        }

        Accumulator ??= current;
        PendingOperation = operation;
        IsEnteringNumber = false;
        Expression = $"{Format(Accumulator.Value)} {Symbol(operation)}";
    }

    /// <summary>Нажатие кнопки «=».</summary>
    public void Evaluate()
    {
        LastCompletedExpression = null;

        if (HasError)
        {
            return;
        }

        if (PendingOperation == BinaryOperation.None)
        {
            if (!TryGetCurrent(out decimal value))
            {
                return;
            }

            CurrentInput = Format(value);
            IsEnteringNumber = false;
            Expression = string.Empty;
            return;
        }

        if (!TryGetCurrent(out decimal right))
        {
            return;
        }

        decimal left = Accumulator ?? 0m;

        // «5 + =» — калькулятор использует текущее значение как второй операнд.
        if (!IsEnteringNumber)
        {
            right = left;
        }

        BinaryOperation operation = PendingOperation;

        if (!TryApply(left, right, operation))
        {
            return;
        }

        decimal result = _lastResult ?? 0m;
        LastCompletedExpression =
            $"{Format(left)} {Symbol(operation)} {Format(right)} = {Format(result)}";

        Accumulator = result;
        CurrentInput = Format(result);
        PendingOperation = BinaryOperation.None;
        IsEnteringNumber = false;
        Expression = LastCompletedExpression;
    }

    /// <summary>Смена знака текущего числа.</summary>
    public void ToggleSign()
    {
        if (HasError)
        {
            return;
        }

        if (CurrentInput == "0" || CurrentInput == "0.")
        {
            return;
        }

        if (CurrentInput.StartsWith('-'))
        {
            CurrentInput = CurrentInput[1..];
        }
        else
        {
            CurrentInput = "-" + CurrentInput;
        }

        if (PendingOperation == BinaryOperation.None)
        {
            Accumulator = ParseOrZero(CurrentInput);
        }
    }

    /// <summary>Удаление последней введённой цифры.</summary>
    public void Backspace()
    {
        if (HasError || !IsEnteringNumber)
        {
            return;
        }

        if (CurrentInput.Length <= 1 ||
            (CurrentInput.Length == 2 && CurrentInput.StartsWith('-')))
        {
            CurrentInput = "0";
        }
        else
        {
            CurrentInput = CurrentInput[..^1];
        }

        if (CurrentInput is "-" or "")
        {
            CurrentInput = "0";
        }
    }

    /// <summary>
    /// Загружает готовое число (используется при загрузке сохранённого результата).
    /// </summary>
    public void SetValue(decimal value)
    {
        Clear();
        CurrentInput = Format(value);
        Accumulator = value;
        IsEnteringNumber = false;
        Expression = string.Empty;
    }

    /// <summary>Форматирование числа без экспоненциальной записи.</summary>
    public static string Format(decimal value)
    {
        return value.ToString("0.############################", Culture);
    }

    private bool TryGetCurrent(out decimal value)
    {
        string text = CurrentInput;

        if (text.EndsWith('.'))
        {
            text = text[..^1];
        }

        if (text is "-" or "")
        {
            value = 0m;
            return true;
        }

        if (decimal.TryParse(text, NumberStyles.Number, Culture, out value))
        {
            return true;
        }

        SetError("Некорректный ввод");
        value = 0m;
        return false;
    }

    private decimal ParseOrZero(string text)
    {
        return decimal.TryParse(text, NumberStyles.Number, Culture, out decimal value)
            ? value
            : 0m;
    }

    private bool TryApply(decimal left, decimal right, BinaryOperation operation)
    {
        try
        {
            _lastResult = operation switch
            {
                BinaryOperation.Add => left + right,
                BinaryOperation.Subtract => left - right,
                BinaryOperation.Multiply => left * right,
                BinaryOperation.Divide => right == 0m
                    ? throw new DivideByZeroException()
                    : left / right,
                _ => right
            };

            if (_lastResult is decimal result &&
                (result > decimal.MaxValue || result < decimal.MinValue))
            {
                SetError("Переполнение: слишком большое число");
                return false;
            }

            return true;
        }
        catch (DivideByZeroException)
        {
            SetError("Ошибка: деление на ноль");
            return false;
        }
        catch (OverflowException)
        {
            SetError("Переполнение: слишком большое число");
            return false;
        }
    }

    private void SetError(string message)
    {
        HasError = true;
        ErrorMessage = message;
        Accumulator = null;
        PendingOperation = BinaryOperation.None;
        IsEnteringNumber = false;
        Expression = string.Empty;
        _lastResult = null;
    }

    private static string Symbol(BinaryOperation operation)
    {
        return operation switch
        {
            BinaryOperation.Add => "+",
            BinaryOperation.Subtract => "−",
            BinaryOperation.Multiply => "×",
            BinaryOperation.Divide => "÷",
            _ => string.Empty
        };
    }
}
