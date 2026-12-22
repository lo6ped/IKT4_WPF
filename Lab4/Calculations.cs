namespace Lab4
{
    // Вычисления для четырёх вкладок.
    static class Calculations
    {
        // 1. Поиск минимума. При равенстве предпочитаем элемент на диагонали.
        public static void FindMinimum(int[,] a, out int row, out int col)
        {
            row = 0;
            col = 0;
            int n = a.GetLength(0);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (a[i, j] < a[row, col] ||
                        (a[i, j] == a[row, col] && i == j && row != col))
                    {
                        row = i;
                        col = j;
                    }
                }
            }
        }

        // После обмена строк элемент [row, col] окажется в [col, col].
        public static void SwapRows(int[,] a, int row, int col)
        {
            if (row == col) return;
            for (int j = 0; j < a.GetLength(1); j++)
            {
                int temp = a[row, j];
                a[row, j] = a[col, j];
                a[col, j] = temp;
            }
        }

        // 2. Сбережения за 12 месяцев.
        public static decimal Savings(decimal income)
        {
            return income * 0.3m * 12;
        }

        // 3. При x = 0 выбираем вторую ветвь.
        public static double Function(double x)
        {
            if (x < 0)
                return 1.0 / x;
            else
                return 2 * x * x;
        }

        // 4. Каждый шаг цикла соответствует двум годам.
        public static int Harvest(out decimal tons, out decimal previous)
        {
            int year = 1990;
            tons = 20m;
            previous = tons;
            while (tons >= 2m)
            {
                previous = tons;
                tons = tons * 0.8m;
                year += 2;
            }
            return year;
        }
    }
}
