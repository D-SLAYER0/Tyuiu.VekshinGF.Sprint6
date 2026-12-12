using Tyuiu.VekshinGF.Sprint6.Task5.V24.Lib;
using System.Windows.Forms.DataVisualization.Charting;
namespace Tyuiu.VekshinGF.Sprint6.Task5.V24
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonResult_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            // Путь к файлу (ищем в папке с программой)
            string path = @"C:\Users\Maat7\source\repos\Tyuiu.VekshinGF.Sprint6\InPutFileTask5V24.txt";

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл InPutFileTask5V24.txt не найден!\nПоложите его в папку: " + AppDomain.CurrentDomain.BaseDirectory, "Ошибка");
                return;
            }

            double[] res = ds.LoadFromDataFile(path);

            if (res.Length == 0)
            {
                MessageBox.Show("В файле не найдено нулей.", "Результат");
                dataGridView1.DataSource = null;
                chart1.Series.Clear();
                return;
            }

            // --- 1. ВЫВОД В DATAGRIDVIEW ---
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Index", "Порядковый номер");
            dataGridView1.Columns.Add("Value", "Значение");

            for (int i = 0; i < res.Length; i++)
            {
                dataGridView1.Rows.Add(i + 1, res[i].ToString("F3"));
            }

            // ПОСТРОЕНИЕ ДИАГРАММЫ ---
            chart1.Series.Clear();

            // Создаем круговую диаграмму (так как значения все нули, обычный график будет пустым)
            // Мы покажем соотношение количества нулей (например, сколько раз встретился 0)
            Series series = new Series("Нули");
            series.ChartType = SeriesChartType.Pie; // Круговая диаграмма
            series.IsValueShownAsLabel = true; // Показывать значения на графике

            // Добавляем на график точку с количеством найденных нулей
            series.Points.AddXY("Найдено нулей", res.Length);

            chart1.Series.Add(series);
            chart1.Titles.Clear();
            chart1.Titles.Add("Количество элементов, равных 0");
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа читает данные из файла, находит все нули и выводит их в таблицу и на диаграмму.\n\nВыполнил: Векшин Г. Ф.", "Справка");
        }
    }
}

