using Tyuiu.VekshinGF.Sprint6.Task3.V12.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task3.V12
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

            // Исходная матрица из задания
            int[,] matrix = new int[,]
            {
                { -6, -13, -1, -7, 10 },
                { 14, -18, 18, 1, 11 },
                { -2, -17, -15, -10, -8 },
                { 19, -4, -6, -11, 8 },
                { -17, 17, 14, 13, 19 }
            };

            // Вызываем метод
            int[,] res = ds.Calculate(matrix);

            // Настраиваем DataGridView
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            int cols = res.GetLength(1);
            int rows = res.GetLength(0);

            // Добавляем 5 колонок
            for (int j = 0; j < cols; j++)
            {
                dataGridView1.Columns.Add("col" + j, "Столбец " + (j + 1));
            }

            // Заполняем таблицу
            for (int i = 0; i < rows; i++)
            {
                object[] rowData = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowData[j] = res[i, j];
                }
                dataGridView1.Rows.Add(rowData);
            }
        }
     }
}
