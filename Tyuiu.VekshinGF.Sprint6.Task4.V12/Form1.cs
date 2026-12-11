using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.VekshinGF.Sprint6.Task4.V12.Lib;

namespace Tyuiu.VekshinGF.Sprint6.Task4.V12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonResult_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                // Получаем значения начала и конца диапазона из полей ввода
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxStop.Text);

                // Получаем массив значений функции из библиотеки
                double[] res = ds.GetMassFunction(startValue, stopValue);

                // --- 1. НАСТРОЙКА ТАБЛИЦЫ И ГРАФИКА ---
                dataGridView1.Rows.Clear();
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add("X", "X");
                dataGridView1.Columns.Add("F", "F(x)");

                // Очищаем старые точки и меняем тип графика со столбцов на плавную линию
                chart1.Series[0].Points.Clear();
                chart1.Series[0].ChartType = SeriesChartType.Spline;
                chart1.Series[0].BorderWidth = 3;
                chart1.Series[0].Name = "F(x)";

                // Добавляем подписи осей
                chart1.ChartAreas[0].AxisX.Title = "Ось X";
                chart1.ChartAreas[0].AxisY.Title = "Ось Y";

                // --- 2. ЗАПОЛНЕНИЕ ТАБЛИЦЫ И ОТРИСОВКА ТОЧЕК НА ГРАФИКЕ ---
                int x = startValue;
                for (int i = 0; i < res.Length; i++)
                {
                    textBoxResult.AppendText($"{x}\t{res[i]:F2}\r\n");
                    chart1.Series[0].Points.AddXY(x, res[i]);
                    x++;
                }

                // --- 3. СОХРАНЕНИЕ РЕЗУЛЬТАТА В ФАЙЛ ---
                string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V12.txt");
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine("X\tF(x)");
                    x = startValue;
                    for (int i = 0; i < res.Length; i++)
                    {
                        writer.WriteLine($"{x}\t{res[i]:F2}");
                        x++;
                    }
                }

                MessageBox.Show("Данные сохранены в файл:\n" + path, "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
