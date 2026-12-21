using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using System;
using System.Collections.Generic;

namespace Gematria.Linux;

public partial class MainWindow : Window
{
    private readonly ComboBox _methodComboBox;
    private readonly TextBlock _methodDescriptionText;
    private readonly TextBlock _valueText;
    private readonly TextBlock _breakdownText;
    private readonly TextBox _inputTextBox;
    private readonly Grid _letterKeypadGrid;
    private bool _initialized;

    public MainWindow()
        : this(Array.Empty<string>())
    {
    }

    public MainWindow(string[]? args)
    {
        AvaloniaXamlLoader.Load(this);

        _methodComboBox = this.FindControl<ComboBox>("MethodComboBox")
            ?? throw new InvalidOperationException("MethodComboBox was not found.");
        _methodDescriptionText = this.FindControl<TextBlock>("MethodDescriptionText")
            ?? throw new InvalidOperationException("MethodDescriptionText was not found.");
        _valueText = this.FindControl<TextBlock>("ValueText")
            ?? throw new InvalidOperationException("ValueText was not found.");
        _breakdownText = this.FindControl<TextBlock>("BreakdownText")
            ?? throw new InvalidOperationException("BreakdownText was not found.");
        _inputTextBox = this.FindControl<TextBox>("InputTextBox")
            ?? throw new InvalidOperationException("InputTextBox was not found.");
        _letterKeypadGrid = this.FindControl<Grid>("LetterKeypadGrid")
            ?? throw new InvalidOperationException("LetterKeypadGrid was not found.");

        CreateLetterKeypad();
        ApplyStartupArguments(args);
        _initialized = true;
        UpdateMethodDescription();
        UpdateValue();
    }

    private GematriaMethod SelectedMethod => GematriaCalculator.MethodFromIndex(_methodComboBox.SelectedIndex);

    private void CreateLetterKeypad()
    {
        IReadOnlyList<char> keypadLetters = GematriaCalculator.KeypadLetters;
        for (int index = 0; index < keypadLetters.Count; index++)
        {
            char letter = keypadLetters[index];
            var button = new Button
            {
                Content = letter.ToString(),
                Classes = { "letterKey" }
            };

            button.Click += (_, _) => InsertAtSelection(letter.ToString());
            Grid.SetRow(button, index / 7);
            Grid.SetColumn(button, 6 - index % 7);
            _letterKeypadGrid.Children.Add(button);
        }
    }

    private void ApplyStartupArguments(string[]? args)
    {
        if (args is null || args.Length == 0)
        {
            return;
        }

        for (int index = 0; index < args.Length; index++)
        {
            string argument = args[index];
            if (argument is "--text" or "-t" && index + 1 < args.Length)
            {
                _inputTextBox.Text = args[++index];
            }
            else if (argument is "--method" or "-m" && index + 1 < args.Length)
            {
                _methodComboBox.SelectedIndex = ParseMethodIndex(args[++index]);
            }
        }
    }

    private static int ParseMethodIndex(string value) => value.Trim().ToLowerInvariant() switch
    {
        "gadol" or "1" => 1,
        "siduri" or "2" => 2,
        "katan" or "3" => 3,
        _ => 0
    };

    private void InputTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_initialized)
        {
            UpdateValue();
        }
    }

    private void MethodComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (!_initialized)
        {
            return;
        }

        UpdateMethodDescription();
        UpdateValue();
    }

    private void UpdateMethodDescription()
    {
        _methodDescriptionText.Text = GematriaCalculator.GetMethodDescription(SelectedMethod);
    }

    private void UpdateValue()
    {
        string text = _inputTextBox.Text ?? string.Empty;
        GematriaMethod method = SelectedMethod;
        _valueText.Text = GematriaCalculator.Calculate(text, method).ToString("N0");
        _breakdownText.Text = GematriaCalculator.FormatBreakdown(text, method);
    }

    private void InsertAtSelection(string value)
    {
        string current = _inputTextBox.Text ?? string.Empty;
        int start = Math.Clamp(_inputTextBox.SelectionStart, 0, current.Length);
        int end = Math.Clamp(_inputTextBox.SelectionEnd, 0, current.Length);
        if (end < start)
        {
            (start, end) = (end, start);
        }

        int length = end - start;
        _inputTextBox.Text = current.Remove(start, length).Insert(start, value);
        _inputTextBox.SelectionStart = start + value.Length;
        _inputTextBox.SelectionEnd = start + value.Length;
        _inputTextBox.Focus();
    }

    private void ClearButton_Click(object? sender, RoutedEventArgs e)
    {
        _inputTextBox.Text = string.Empty;
        _inputTextBox.Focus();
    }

    private void BackspaceButton_Click(object? sender, RoutedEventArgs e)
    {
        string current = _inputTextBox.Text ?? string.Empty;
        int start = Math.Clamp(_inputTextBox.SelectionStart, 0, current.Length);
        int end = Math.Clamp(_inputTextBox.SelectionEnd, 0, current.Length);
        if (end < start)
        {
            (start, end) = (end, start);
        }

        int length = end - start;
        if (length == 0 && start > 0)
        {
            start--;
            length = 1;
        }

        if (length > 0)
        {
            _inputTextBox.Text = current.Remove(start, length);
            _inputTextBox.SelectionStart = start;
            _inputTextBox.SelectionEnd = start;
        }

        _inputTextBox.Focus();
    }

    private void SpaceButton_Click(object? sender, RoutedEventArgs e)
    {
        InsertAtSelection(" ");
    }
}
