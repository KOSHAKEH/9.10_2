using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private TextBox historyTextBox;
        private TextBox currentTextBox;
        private string currentNumber = "";
        private string history = "";
        private double? lastResult = null;
        private string lastOperator = null;

        public MainWindow()
        {
            InitializeComponent();

            Grid mainGrid = new Grid();
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            historyTextBox = new TextBox
            {
                IsReadOnly = true,
                Margin = new Thickness(5),
                FontSize = 14,
                TextAlignment = TextAlignment.Right
            };
            Grid.SetRow(historyTextBox, 0);

            currentTextBox = new TextBox
            {
                IsReadOnly = true,
                Margin = new Thickness(5),
                FontSize = 20,
                TextAlignment = TextAlignment.Right,
                Text = "0"
            };
            Grid.SetRow(currentTextBox, 1);

            Grid buttonGrid = new Grid
            {
                Margin = new Thickness(5)
            };
            for (int i = 0; i < 5; i++)
                buttonGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            for (int i = 0; i < 4; i++)
                buttonGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(buttonGrid, 2);

            (string Content, int Row, int Col, Action Click)[] buttons = new (string, int, int, Action)[]
            {
                ("C", 0, 0, ClearAll),
                ("CE", 0, 1, ClearEntry),
                ("<", 0, 2, Backspace),
                ("/", 0, 3, () => SetOperator("/")),
                ("7", 1, 0, () => AppendDigit("7")),
                ("8", 1, 1, () => AppendDigit("8")),
                ("9", 1, 2, () => AppendDigit("9")),
                ("*", 1, 3, () => SetOperator("*")),
                ("4", 2, 0, () => AppendDigit("4")),
                ("5", 2, 1, () => AppendDigit("5")),
                ("6", 2, 2, () => AppendDigit("6")),
                ("-", 2, 3, () => SetOperator("-")),
                ("1", 3, 0, () => AppendDigit("1")),
                ("2", 3, 1, () => AppendDigit("2")),
                ("3", 3, 2, () => AppendDigit("3")),
                ("+", 3, 3, () => SetOperator("+")),
                ("0", 4, 0, () => AppendDigit("0")),
                (".", 4, 1, AppendDecimalPoint),
                ("=", 4, 2, Calculate),
                ("", 4, 3, () => { })
            };

            foreach (var btn in buttons)
            {
                if (string.IsNullOrEmpty(btn.Content)) continue;
                Button button = new Button
                {
                    Content = btn.Content,
                    Margin = new Thickness(2),
                    FontSize = 16
                };
                button.Click += (s, e) => btn.Click();
                Grid.SetRow(button, btn.Row);
                Grid.SetColumn(button, btn.Col);
                buttonGrid.Children.Add(button);
            }

            mainGrid.Children.Add(historyTextBox);
            mainGrid.Children.Add(currentTextBox);
            mainGrid.Children.Add(buttonGrid);
            Content = mainGrid;
        }

        private void AppendDigit(string digit)
        {
            if (currentNumber == "0" && digit != "0")
                currentNumber = digit;
            else if (currentNumber != "0" || digit == "0")
                currentNumber += digit;
            UpdateCurrentText();
        }

        private void AppendDecimalPoint()
        {
            if (!currentNumber.Contains("."))
            {
                currentNumber = currentNumber == "" ? "0." : currentNumber + ".";
            }
            UpdateCurrentText();
        }

        private void SetOperator(string op)
        {
            if (string.IsNullOrEmpty(currentNumber)) return;

            if (lastResult.HasValue && lastOperator != null)
            {
                Calculate();
            }
            else
            {
                lastResult = double.Parse(currentNumber);
            }

            lastOperator = op;
            history = $"{lastResult} {op}";
            currentNumber = "";
            UpdateTextBoxes();
        }

        private void Calculate()
        {
            if (string.IsNullOrEmpty(currentNumber) || lastResult == null || lastOperator == null) return;

            try
            {
                double current = double.Parse(currentNumber);
                double result = lastOperator switch
                {
                    "+" => lastResult.Value + current,
                    "-" => lastResult.Value - current,
                    "*" => lastResult.Value * current,
                    "/" => current != 0 ? lastResult.Value / current : throw new DivideByZeroException(),
                    _ => lastResult.Value
                };

                history = $"{lastResult} {lastOperator} {current} =";
                lastResult = result;
                currentNumber = result.ToString();
                lastOperator = null;
                UpdateTextBoxes();
            }
            catch (DivideByZeroException)
            {
                currentNumber = "Error";
                history = "";
                lastResult = null;
                lastOperator = null;
                UpdateTextBoxes();
            }
        }

        private void ClearEntry()
        {
            currentNumber = "";
            UpdateCurrentText();
        }

        private void ClearAll()
        {
            currentNumber = "";
            history = "";
            lastResult = null;
            lastOperator = null;
            UpdateTextBoxes();
        }

        private void Backspace()
        {
            if (currentNumber.Length > 0)
            {
                currentNumber = currentNumber.Substring(0, currentNumber.Length - 1);
                if (currentNumber == "") currentNumber = "0";
            }
            UpdateCurrentText();
        }

        private void UpdateCurrentText()
        {
            currentTextBox.Text = currentNumber == "" ? "0" : currentNumber;
        }

        private void UpdateTextBoxes()
        {
            historyTextBox.Text = history;
            UpdateCurrentText();
        }
    }
}