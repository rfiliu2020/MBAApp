namespace MBAApp.Behaviors;

// Behavior para permitir solo números en Entry
public class NumericValidationBehavior : Behavior<Entry>
{
    public bool AllowDecimals { get; set; } = true;
    public bool AllowNegative { get; set; } = false;

    protected override void OnAttachedTo(Entry entry)
    {
        base.OnAttachedTo(entry);
        entry.TextChanged += OnTextChanged;
    }

    protected override void OnDetachingFrom(Entry entry)
    {
        entry.TextChanged -= OnTextChanged;
        base.OnDetachingFrom(entry);
    }

    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (sender is not Entry entry)
            return;

        var text = e.NewTextValue;
        if (string.IsNullOrWhiteSpace(text))
            return;

        var isValid = IsNumeric(text);
        if (!isValid)
        {
            entry.Text = e.OldTextValue;
        }
    }

    private bool IsNumeric(string text)
    {
        bool hasDecimal = false;
        bool hasNegative = false;

        for (int i = 0; i < text.Length; i++)
        {
            var c = text[i];

            if (c == '-')
            {
                if (!AllowNegative || i != 0 || hasNegative)
                    return false;
                hasNegative = true;
                continue;
            }

            if (c == '.' || c == ',')
            {
                if (!AllowDecimals || hasDecimal)
                    return false;
                hasDecimal = true;
                continue;
            }

            if (!char.IsDigit(c))
                return false;
        }

        return true;
    }
}
