using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.LazutinVS.Sprint7.Project.V2.Lib;

namespace Tyuiu.LazutinVS.Sprint7.Project.V2
{
    public partial class FormMain_LVS : Form
    {
        DataService ds = new DataService();
        string openFilePath;
        DataTable dataTable = new DataTable();

        public FormMain_LVS()
        {
            InitializeComponent();
            SetupInterface();
        }
        private void SetupInterface()
        {
            // Настройка подсказок
            toolTipHelp_LVS.SetToolTip(buttonOpenFile_LVS, "Открыть файл формата CSV для обработки");
            toolTipHelp_LVS.SetToolTip(buttonSaveFile_LVS, "Сохранить текущую таблицу в CSV");
            toolTipHelp_LVS.SetToolTip(buttonStats_LVS, "Построить график и рассчитать статистику");
            toolTipHelp_LVS.SetToolTip(buttonHelp_LVS, "Сведения о программе");

            // Настройка диалогов
            openFileDialog_LVS.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialog_LVS.Filter = "Значения, разделенные запятыми (*.csv)|*.csv|Все файлы (*.*)|*.*";

            // Начальная настройка графика
            chartDiagr_LVS.Titles.Add("Стоимость поставок по магазинам");
            chartDiagr_LVS.ChartAreas[0].AxisX.Title = "Магазины";
            chartDiagr_LVS.ChartAreas[0].AxisY.Title = "Стоимость (руб.)";
        }

        // --- ЧТЕНИЕ ФАЙЛА ---
        private void buttonOpenFile_LVS_Click(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog_LVS.ShowDialog() == DialogResult.OK)
                {
                    openFilePath = openFileDialog_LVS.FileName;

                    // Читаем в DataTable для удобства привязки к Grid
                    dataTable = ReadCsvToDataTable(openFilePath);
                    dataGridView_LVS.DataSource = dataTable;

                    // Настройка ширины колонок
                    dataGridView_LVS.Columns[0].Width = 50; // ID
                    dataGridView_LVS.Columns[4].Width = 100; // Стоимость

                    buttonStats_LVS.Enabled = true;
                    buttonSaveFile_LVS.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка чтения файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable ReadCsvToDataTable(string filePath)
        {
            DataTable dt = new DataTable();
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            if (lines.Length > 0)
            {
                // Заголовки (первая строка)
                string[] headers = lines[0].Split(';');
                foreach (string header in headers)
                {
                    dt.Columns.Add(header);
                }

                // Данные
                for (int i = 1; i < lines.Length; i++)
                {
                    string[] cells = lines[i].Split(';');
                    dt.Rows.Add(cells);
                }
            }
            return dt;
        }



        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void chartDiagr_LVS_Click(object sender, EventArgs e)
        {

        }



        //// --- ПОИСК / ФИЛЬТРАЦИЯ ---
        private void textBoxSearch_LVS_TextChanged_1(object sender, EventArgs e)
        {
            // Фильтрация по названию магазина (предполагаем, что это колонка 1)
            // или поставщика (колонка 3). Ищем везде.
            try
            {
                string filter = textBoxSearch_LVS.Text;
                if (!string.IsNullOrEmpty(filter))
                {
                    // Предполагаем имена колонок как в CSV
                    // (StoreName LIKE '%text%' OR SupplierName LIKE '%text%')
                    // Для примера фильтруем по второй колонке (индекс 1)
                    (dataGridView_LVS.DataSource as DataTable).DefaultView.RowFilter =
                        $"[{dataTable.Columns[1].ColumnName}] LIKE '%{filter}%' OR [{dataTable.Columns[3].ColumnName}] LIKE '%{filter}%'";
                }
                else
                {
                    (dataGridView_LVS.DataSource as DataTable).DefaultView.RowFilter = "";
                }
            }
            catch
            {
                // Игнорируем ошибки фильтрации при пустых данных
            }
        }

        private void ButtonSaveFile_LVS_Click(object sender, EventArgs e)
        {
            try
            {
                saveFileDialog_LVS.FileName = "OutPutFileProjectV2.csv";
                if (saveFileDialog_LVS.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialog_LVS.FileName;
                    StringBuilder sb = new StringBuilder();

                    // Заголовки
                    for (int i = 0; i < dataGridView_LVS.Columns.Count; i++)
                    {
                        sb.Append(dataGridView_LVS.Columns[i].HeaderText);
                        if (i < dataGridView_LVS.Columns.Count - 1)
                        {
                            sb.Append(";");
                        }
                    }
                    sb.AppendLine();

                    // Строки (только видимые при фильтрации)
                    foreach (DataGridViewRow row in dataGridView_LVS.Rows)
                    {
                        if (!row.IsNewRow && row.Visible)
                        {
                            for (int c = 0; c < row.Cells.Count; c++)
                            {
                                string cellValue = row.Cells[c].Value?.ToString() ?? "";

                                // Обработка значений с точкой с запятой (экранирование)
                                if (cellValue.Contains(";"))
                                {
                                    cellValue = $"\"{cellValue}\"";
                                }

                                sb.Append(cellValue);

                                if (c < row.Cells.Count - 1)
                                {
                                    sb.Append(";");
                                }
                            }
                            sb.AppendLine();
                        }
                    }

                    File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Файл успешно сохранен!\nПуть: {path}", "Информация",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonStats_LVS_Click(object sender, EventArgs e)
        {
            try
            {
                // ============ ЧАСТЬ 1: СТАТИСТИКА ============
                // Получаем данные из DataGridView
                int rowCount = 0;
                double sum = 0;
                double min = double.MaxValue;
                double max = double.MinValue;
                List<double> costs = new List<double>();

                foreach (DataGridViewRow row in dataGridView_LVS.Rows)
                {
                    if (row != null && !row.IsNewRow)
                    {
                        // Проверяем, что есть 5 столбцов
                        if (row.Cells.Count > 4)
                        {
                            // Берем значение стоимости (столбец 5, индекс 4)
                            object cellValue = row.Cells[4].Value;

                            if (cellValue != null)
                            {
                                string costStr = cellValue.ToString();
                                if (!string.IsNullOrWhiteSpace(costStr))
                                {
                                    // Нормализуем строку
                                    string normalized = costStr.Replace(',', '.').Trim();

                                    if (double.TryParse(normalized,
                                        System.Globalization.NumberStyles.Any,
                                        System.Globalization.CultureInfo.InvariantCulture,
                                        out double cost))
                                    {
                                        sum += cost;
                                        costs.Add(cost);

                                        if (cost < min) min = cost;
                                        if (cost > max) max = cost;

                                        rowCount++;
                                    }
                                }
                            }
                        }
                    }
                }

                // Рассчитываем среднее
                double avg = rowCount > 0 ? sum / rowCount : 0;

                // Если min/max не изменились (не было данных), устанавливаем в 0
                if (min == double.MaxValue) min = 0;
                if (max == double.MinValue) max = 0;

                // Выводим статистику ВРУЧНУЮ
                textBoxStats_LVS.Text =
                    $"Количество записей: {rowCount}" + Environment.NewLine +
                    $"Сумма поставок: {sum:F2}" + Environment.NewLine +
                    $"Средняя стоимость: {avg:F2}" + Environment.NewLine +
                    $"Min стоимость: {min:F2}" + Environment.NewLine +
                    $"Max стоимость: {max:F2}";


                // ============ ГРАФИК ============

                // Полностью очищаем график
                chartDiagr_LVS.Series.Clear();

                // Если нет ChartArea, создаем
                if (chartDiagr_LVS.ChartAreas.Count == 0)
                {
                    chartDiagr_LVS.ChartAreas.Add("Default");
                }

                // Создаем серию
                Series series = new Series("Стоимость поставок");
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;
                series.LabelFormat = "N2";

                int pointIndex = 0;

                foreach (DataGridViewRow row in dataGridView_LVS.Rows)
                {
                    if (row != null && !row.IsNewRow && row.Visible)
                    {
                        // Проверяем наличие ячеек
                        if (row.Cells.Count > 4)
                        {
                            var shopCell = row.Cells[1];
                            var costCell = row.Cells[4];

                            if (shopCell != null && shopCell.Value != null &&
                                costCell != null && costCell.Value != null)
                            {
                                string shopName = shopCell.Value.ToString()?.Trim() ?? "Без названия";
                                string costStr = costCell.Value.ToString()?.Trim() ?? "";

                                // Заменяем запятую на точку для парсинга
                                costStr = costStr.Replace(',', '.');

                                if (double.TryParse(costStr,
                                    System.Globalization.NumberStyles.Any,
                                    System.Globalization.CultureInfo.InvariantCulture,
                                    out double cost))
                                {
                                    DataPoint point = new DataPoint();
                                    point.XValue = pointIndex;
                                    point.YValues = new double[] { cost };
                                    point.AxisLabel = shopName;
                                    point.Label = cost.ToString("N2");
                                    series.Points.Add(point);
                                    pointIndex++;
                                }
                            }
                        }
                    }
                }

                // Добавляем серию только если есть точки
                if (series.Points.Count > 0)
                {
                    chartDiagr_LVS.Series.Add(series);

                    // Настраиваем оси
                    ChartArea area = chartDiagr_LVS.ChartAreas[0];
                    area.AxisX.Title = "Магазины";
                    area.AxisX.Interval = 1;
                    area.AxisX.LabelStyle.Angle = -45;
                    area.AxisY.Title = "Стоимость (руб.)";
                    area.AxisY.Minimum = 0;

                    chartDiagr_LVS.Refresh();
                }
                else
                {
                    // Если нет данных для графика
                    series.Points.AddXY(0, 10000);
                    series.Points[0].AxisLabel = "Нет данных";
                    series.Points[0].Label = "0";
                    chartDiagr_LVS.Series.Add(series);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета статистики: {ex.Message}\n\n" +
                               $"Тип ошибки: {ex.GetType()}\n" +
                               $"Метод: {ex.TargetSite}\n" +
                               $"Стек вызовов:\n{ex.StackTrace}",
                               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //// --- СПРАВКА ---

        private void buttonHelp_LVS_Click_1(object sender, EventArgs e)
        {
            FormAbout_LVS formAbout = new FormAbout_LVS();
            formAbout.ShowDialog();
        }

    }
}
