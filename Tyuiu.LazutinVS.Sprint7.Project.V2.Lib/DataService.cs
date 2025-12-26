using System.Text;

namespace Tyuiu.LazutinVS.Sprint7.Project.V2.Lib
{
    public class DataService
    {
        
        public string[,] LoadDataFromFile(string path) // чтениt данных из csv в двумерный массив
        {
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            // Пропускаем заголовок, если он есть, или считаем строки
            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;

            string[,] array = new string[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] line_r = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    array[i, j] = line_r[j];
                }
            }
            return array;
        }

        // --- Статистические методы ---

        // Подсчет общей суммы поставок (столбец 4 - индекс, если формат: ID;Store;Addr;Supplier;Cost)
        public double GetTotalSupplyCost(string[,] data)
        {
            double sum = 0;
            // Начинаем с 1, если 0 - это заголовок
            for (int i = 1; i < data.GetLength(0); i++)
            {
                if (double.TryParse(data[i, 4], out double val))
                {
                    sum += val;
                }
            }
            return Math.Round(sum, 2);
        }

        
        public double GetAverageSupplyCost(string[,] data) // средняя стоимость
        {
            double sum = GetTotalSupplyCost(data);
            int count = data.GetLength(0) - 1; // Минус заголовок
            if (count <= 0) return 0;
            return Math.Round(sum / count, 2);
        }

        
        public double GetMaxSupplyCost(string[,] data) // максимальная стоимость
        {
            double max = double.MinValue;
            for (int i = 1; i < data.GetLength(0); i++)
            {
                if (double.TryParse(data[i, 4], out double val))
                {
                    if (val > max) max = val;
                }
            }
            return max;
        }

        // Поиск минимальной стоимости
        public double GetMinSupplyCost(string[,] data)
        {
            double min = double.MaxValue;
            for (int i = 1; i < data.GetLength(0); i++)
            {
                if (double.TryParse(data[i, 4], out double val))
                {
                    if (val < min) min = val;
                }
            }
            return min;
        }
    }
}
