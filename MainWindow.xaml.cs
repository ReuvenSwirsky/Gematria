using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml.Media;
using System.Collections.Generic;
using Windows.UI;

namespace Gematria
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Title = "Gematria";

            if (MicaController.IsSupported())
            {
                SystemBackdrop = new MicaBackdrop
                {
                    Kind = MicaKind.Base
                };
            }

            CreateLetterKeypad();
            MethodComboBox.SelectedIndex = 0;
        }

        private void CreateLetterKeypad()
        {
            IReadOnlyList<char> keypadLetters = GematriaCalculator.KeypadLetters;
            for (int index = 0; index < keypadLetters.Count; index++)
            {
                char letter = keypadLetters[index];
                var button = new Button
                {
                    Content = letter.ToString(),
                    MinWidth = 56,
                    MinHeight = 60,
                    Margin = new Thickness(4),
                    Padding = new Thickness(4),
                    FontSize = 28,
                    Foreground = new SolidColorBrush(Color.FromArgb(255, 53, 39, 26)),
                    Background = new SolidColorBrush(Color.FromArgb(255, 242, 230, 207)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(255, 185, 157, 112)),
                    BorderThickness = new Thickness(0, 0, 0, 4),
                    CornerRadius = new CornerRadius(10),
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                AutomationProperties.SetName(button, $"Hebrew letter {letter}");
                button.Click += (_, _) => InsertAtSelection(letter.ToString());
                Grid.SetRow(button, index / 7);
                Grid.SetColumn(button, 6 - index % 7);
                LetterKeypadGrid.Children.Add(button);
            }
        }

        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateValue();
        }

        private void MethodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateMethodDescription();
            UpdateValue();
        }

        private GematriaMethod SelectedMethod => GematriaCalculator.MethodFromIndex(MethodComboBox.SelectedIndex);

        private void UpdateMethodDescription()
        {
            MethodDescriptionText.Text = GematriaCalculator.GetMethodDescription(SelectedMethod);
        }

        private void UpdateValue()
        {
            ValueText.Text = GematriaCalculator.Calculate(InputTextBox.Text, SelectedMethod).ToString("N0");
        }

        private void InsertAtSelection(string value)
        {
            int start = InputTextBox.SelectionStart;
            int length = InputTextBox.SelectionLength;
            InputTextBox.Text = InputTextBox.Text.Remove(start, length).Insert(start, value);
            InputTextBox.SelectionStart = start + value.Length;
            InputTextBox.SelectionLength = 0;
            InputTextBox.Focus(FocusState.Programmatic);
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            InputTextBox.Text = string.Empty;
            InputTextBox.Focus(FocusState.Programmatic);
        }

        private void BackspaceButton_Click(object sender, RoutedEventArgs e)
        {
            int start = InputTextBox.SelectionStart;
            int length = InputTextBox.SelectionLength;
            if (length == 0 && start > 0)
            {
                start--;
                length = 1;
            }

            if (length > 0)
            {
                InputTextBox.Text = InputTextBox.Text.Remove(start, length);
                InputTextBox.SelectionStart = start;
                InputTextBox.SelectionLength = 0;
            }

            InputTextBox.Focus(FocusState.Programmatic);
        }

        private void SpaceButton_Click(object sender, RoutedEventArgs e)
        {
            InsertAtSelection(" ");
        }
    }
}
