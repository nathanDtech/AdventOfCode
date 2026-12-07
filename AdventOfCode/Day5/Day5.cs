namespace AdventOfCode.Day5;

internal class Day5 : IDay
{
    public int DayNumber => 5;

    public async Task<string> GetPartOneResult(StreamReader inputReader)
    {
        var buttons = await GetButtonList(inputReader);

        var result = SumAllButtonPressValues(buttons, 3);
        return result.ToString();
    }

    public async Task<string> GetPartTwoResult(StreamReader inputReader)
    {
        var buttons = await GetButtonList(inputReader);

        var result = SumAllPossibleButtonPressValues(buttons);
        return result.ToString();
    }

    private async Task<IReadOnlyList<ReadOnlyMemory<char>>> GetButtonList(StreamReader inputReader)
    {
        var buttons = await inputReader.ReadToEndAsync();
        return buttons.Split(' ')
                      .Select(x => x.TrimStart('[')
                                    .TrimEnd(']')
                                    .AsMemory()).ToList();
    }

    private int SumAllButtonPressValues(IReadOnlyList<ReadOnlyMemory<char>> buttons, int buttonPressCount)
    {
        var buttonPressIndices = new int[buttonPressCount];
        var values = new HashSet<int>();

        while (buttonPressIndices[0] < buttons.Count)
        {
            var buttonPresses = buttonPressIndices.Select(x => buttons[x]);

            var value = GetValueForButtonPresses(buttonPresses);
            values.Add(value);

            buttonPressIndices[^1]++;

            for (var i = buttonPressCount - 1; i >= 0; i--)
            {
                if (buttonPressIndices[i] < buttons.Count || i <= 0)
                    break;

                buttonPressIndices[i - 1]++;
                buttonPressIndices[i] = 0;
            }
        }

        return values.Sum();
    }

    private int SumAllPossibleButtonPressValues(IReadOnlyList<ReadOnlyMemory<char>> buttons)
    {
        var values = new HashSet<int>();

        FillPossibleValuesForButtonNode(values, 0, buttons);

        return values.Sum();
    }

    private void FillPossibleValuesForButtonNode(HashSet<int> values, int currentValue, IReadOnlyList<ReadOnlyMemory<char>> buttons)
    {
        foreach (var button in buttons)
        {
            var value = TransformValue(currentValue, button.Span);
            if (value < 10000 && values.Add(value))
                FillPossibleValuesForButtonNode(values, value, buttons);
        }
    }

    private int GetValueForButtonPresses(IEnumerable<ReadOnlyMemory<char>> buttonPresses)
    {
        var value = 0;

        foreach (var buttonPress in buttonPresses)
            value = TransformValue(value, buttonPress.Span);

        return value;
    }

    private int TransformValue(int value, ReadOnlySpan<char> button)
    {
        if (button is "oct")
        {
            var newValue = Convert.ToString(value, 8);
            return int.Parse(newValue);
        }

        if (button is "bksp")
        {
            if (value < 10)
                return 0;

            var newValue = value.ToString()[..^1];
            return int.Parse(newValue);
        }

        if (button.Contains("->", StringComparison.Ordinal))
        {
            var newValue = value.ToString().Replace(button[0], button[3]);
            return int.Parse(newValue);
        }

        if (button.StartsWith('*'))
        {
            var multiplier = int.Parse(button.Slice(1));
            return value * multiplier;
        }

        if (button.StartsWith('/'))
        {
            var divisor = int.Parse(button.Slice(1));
            return value / divisor;
        }

        return int.Parse(value.ToString() + button.ToString());
    }
}