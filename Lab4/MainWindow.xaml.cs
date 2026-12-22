using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Lab4
{
    public partial class MainWindow : Window
    {
        private readonly Random random = new Random();
        private readonly CultureInfo ru = CultureInfo.GetCultureInfo("ru-RU");

        public MainWindow()
        {
            InitializeComponent();
        }

        // Задание 1. Создание квадратной матрицы.
        private void Matrix_Click(object sender, RoutedEventArgs e)
        {
            int n;
            if (!int.TryParse(SizeBox.Text, out n) || n < 1 || n > 30)
            {
                ShowError(SizeBox, "Введите целое число от 1 до 30.");
                return;
            }

            int[,] a = new int[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    a[i, j] = random.Next(1, 100);

            ProcessMatrix(a);
        }

        private void Example_Click(object sender, RoutedEventArgs e)
        {
            SizeBox.Text = "3";
            int[,] a = { { 8, 3, 5 }, { 7, 6, 1 }, { 4, 9, 2 } };
            ProcessMatrix(a);
        }

        private void ProcessMatrix(int[,] a)
        {
            int row, col;
            Calculations.FindMinimum(a, out row, out col);
            int min = a[row, col];
            DrawMatrix(BeforeGrid, a, row, col);

            Calculations.SwapRows(a, row, col);
            DrawMatrix(AfterGrid, a, col, col);

            // Для пользователя нумерация начинается с единицы.
            if (row == col)
                MatrixInfo.Text = $"Минимум {min} уже на диагонали в позиции ({row + 1}, {col + 1}).";
            else
                MatrixInfo.Text = $"Строки {row + 1} и {col + 1} поменялись местами. " +
                                  $"Минимум {min} переместился из ({row + 1}, {col + 1}) в ({col + 1}, {col + 1}).";
        }

        private void DrawMatrix(UniformGrid grid, int[,] a, int minRow, int minCol)
        {
            grid.Children.Clear();
            int n = a.GetLength(0);
            grid.Rows = grid.Columns = n;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    TextBlock cell = new TextBlock();
                    cell.Text = a[i, j].ToString();
                    cell.Width = 37;
                    cell.Height = 32;
                    cell.Margin = new Thickness(1);
                    cell.Padding = new Thickness(0, 5, 0, 0);
                    cell.TextAlignment = TextAlignment.Center;
                    cell.Background = i == j ? Brushes.LightBlue : Brushes.WhiteSmoke;
                    if (i == minRow && j == minCol)
                    {
                        cell.Background = Brushes.SeaGreen;
                        cell.Foreground = Brushes.White;
                        cell.FontWeight = FontWeights.Bold;
                    }
                    grid.Children.Add(cell);
                }
            }
        }

        // Задание 2. Для денежных сумм используется decimal.
        private void Savings_Click(object sender, RoutedEventArgs e)
        {
            decimal income;
            string input = IncomeBox.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                                  CultureInfo.InvariantCulture, out income) || income < 0)
            {
                ShowError(IncomeBox, "Введите неотрицательный доход, например 50000,50.");
                return;
            }

            try
            {
                decimal result = Calculations.Savings(income);
                SavingsBox.Text = result.ToString("N2", ru);
            }
            catch (OverflowException)
            {
                ShowError(IncomeBox, "Слишком большая сумма. Уменьшите доход.");
            }
        }

        // Задание 3. При вводе можно использовать точку или запятую.
        private void Function_Click(object sender, RoutedEventArgs e)
        {
            double x;
            string input = XBox.Text.Trim().Replace(',', '.');
            if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out x)
                || double.IsNaN(x) || double.IsInfinity(x))
            {
                ShowError(XBox, "Введите число, например -2 или 1,5.");
                return;
            }

            double y = Calculations.Function(x);
            if (double.IsInfinity(y) || (y == 0 && x != 0))
            {
                ShowError(XBox, "Результат выходит за диапазон типа double.");
                return;
            }
            YBox.Text = y.ToString("G15", ru);
        }

        // Задание 4. Сравнение двух последовательных урожаев.
        private void Harvest_Click(object sender, RoutedEventArgs e)
        {
            decimal tons, previous;
            int year = Calculations.Harvest(out tons, out previous);
            YearBox.Text = year.ToString();
            HarvestInfo.Text = string.Format(ru,
                "{0} г. — {1:F3} т\n{2} г. — {3:F3} т", year - 2, previous, year, tons);
        }

        private void Income_Changed(object sender, TextChangedEventArgs e)
        {
            if (SavingsBox != null) SavingsBox.Clear();
        }

        private void X_Changed(object sender, TextChangedEventArgs e)
        {
            if (YBox != null) YBox.Clear();
        }

        private void ShowError(TextBox field, string message)
        {
            MessageBox.Show(this, message, "Проверьте ввод", MessageBoxButton.OK, MessageBoxImage.Warning);
            field.Focus();
            field.SelectAll();
        }
    }
}
