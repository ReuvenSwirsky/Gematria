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
        private enum GematriaMethod
        {
            Hechrechi,
            Gadol,
            Siduri,
            Katan
        }

        private static readonly IReadOnlyDictionary<char, int> LetterValues = new Dictionary<char, int>
        {
            ['א'] = 1,
            ['ב'] = 2,
            ['ג'] = 3,
            ['ד'] = 4,
            ['ה'] = 5,
            ['ו'] = 6,
            ['ז'] = 7,
            ['ח'] = 8,
            ['ט'] = 9,
            ['י'] = 10,
            ['כ'] = 20,
            ['ך'] = 20,
            ['ל'] = 30,
            ['מ'] = 40,
            ['ם'] = 40,
            ['נ'] = 50,
            ['ן'] = 50,
            ['ס'] = 60,
            ['ע'] = 70,
            ['פ'] = 80,
            ['ף'] = 80,
            ['צ'] = 90,
            ['ץ'] = 90,
            ['ק'] = 100,
            ['ר'] = 200,
            ['ש'] = 300,
            ['ת'] = 400
        };

        private static readonly IReadOnlyDictionary<char, int> FinalLetterValues = new Dictionary<char, int>
        {
            ['ך'] = 500,
            ['ם'] = 600,
            ['ן'] = 700,
            ['ף'] = 800,
            ['ץ'] = 900
        };

        private static readonly IReadOnlyDictionary<char, int> OrdinalValues = new Dictionary<char, int>
        {
            ['א'] = 1,
            ['ב'] = 2,
            ['ג'] = 3,
            ['ד'] = 4,
            ['ה'] = 5,
            ['ו'] = 6,
            ['ז'] = 7,
            ['ח'] = 8,
            ['ט'] = 9,
            ['י'] = 10,
            ['כ'] = 11,
            ['ך'] = 11,
            ['ל'] = 12,
            ['מ'] = 13,
            ['ם'] = 13,
            ['נ'] = 14,
            ['ן'] = 14,
            ['ס'] = 15,
            ['ע'] = 16,
            ['פ'] = 17,
            ['ף'] = 17,
            ['צ'] = 18,
            ['ץ'] = 18,
            ['ק'] = 19,
            ['ר'] = 20,
            ['ש'] = 21,
            ['ת'] = 22
        };

        private static readonly char[] KeypadLetters =
        {
            'א', 'ב', 'ג', 'ד', 'ה', 'ו', 'ז',
            'ח', 'ט', 'י', 'כ', 'ך', 'ל', 'מ',
            'ם', 'נ', 'ן', 'ס', 'ע', 'פ', 'ף',
            'צ', 'ץ', 'ק', 'ר', 'ש', 'ת'
        };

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
            for (int index = 0; index < KeypadLetters.Length; index++)
            {
                char letter = KeypadLetters[index];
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

        private GematriaMethod SelectedMethod => MethodComboBox.SelectedIndex switch
        {
            1 => GematriaMethod.Gadol,
            2 => GematriaMethod.Siduri,
            3 => GematriaMethod.Katan,
            _ => GematriaMethod.Hechrechi
        };

        private void UpdateMethodDescription()
        {
            MethodDescriptionText.Text = SelectedMethod switch
            {
                GematriaMethod.Gadol => "Final forms use elevated values: ך=500, ם=600, ן=700, ף=800, ץ=900.",
                GematriaMethod.Siduri => "Letters use alphabet positions 1–22; final forms share their base-letter position.",
                GematriaMethod.Katan => "Each letter’s standard value is reduced cyclically to 1–9; final forms match their base letters.",
                _ => "Letters use values 1–400; final forms keep their base-letter values."
            };
        }

        private void UpdateValue()
        {
            long total = 0;
            GematriaMethod method = SelectedMethod;
            foreach (char character in InputTextBox.Text)
            {
                total += GetLetterValue(character, method);
            }

            ValueText.Text = total.ToString("N0");
        }

        private static int GetLetterValue(char character, GematriaMethod method)
        {
            if (!LetterValues.TryGetValue(character, out int standardValue))
            {
                return 0;
            }

            return method switch
            {
                GematriaMethod.Gadol when FinalLetterValues.TryGetValue(character, out int finalValue) => finalValue,
                GematriaMethod.Siduri => OrdinalValues[character],
                GematriaMethod.Katan => (standardValue - 1) % 9 + 1,
                _ => standardValue
            };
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
