using Tyuiu.VekshinGF.Sprint6.Task7.V19.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task7.V19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataService ds = new DataService();
                    // Читаем и изменяем данные
                    int[,] matrix = ds.GetMatrix(openFileDialog.FileName);

                    // Выводим исходную (измененную) матрицу в левую таблицу
                    dataGridViewIn.Rows.Clear();
                    dataGridViewIn.Columns.Clear();

                    int rows = matrix.GetLength(0);
                    int cols = matrix.GetLength(1);

                    for (int j = 0; j < cols; j++)
                        dataGridViewIn.Columns.Add("col" + j, "Столбец " + (j + 1));

                    for (int i = 0; i < rows; i++)
                    {
                        object[] rowData = new object[cols];
                        for (int j = 0; j < cols; j++)
                            rowData[j] = matrix[i, j];
                        dataGridViewIn.Rows.Add(rowData);
                    }

                    // Автоматически переносим результат в правую таблицу
                    dataGridViewOut.Rows.Clear();
                    dataGridViewOut.Columns.Clear();

                    for (int j = 0; j < cols; j++)
                        dataGridViewOut.Columns.Add("col" + j, "Столбец " + (j + 1));

                    for (int i = 0; i < rows; i++)
                    {
                        object[] rowData = new object[cols];
                        for (int j = 0; j < cols; j++)
                            rowData[j] = matrix[i, j];
                        dataGridViewOut.Rows.Add(rowData);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки: " + ex.Message);
                }
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (dataGridViewOut.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для сохранения!");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV файлы (*.csv)|*.csv";
            saveFileDialog.FileName = "OutPutFileTask7.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    int rows = dataGridViewOut.Rows.Count;
                    // Вычитаем 1, так как последняя строка в DataGridView может быть пустой для ввода
                    if (dataGridViewOut.AllowUserToAddRows) rows--;
                    int cols = dataGridViewOut.Columns.Count;

                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        for (int i = 0; i < rows; i++)
                        {
                            string[] values = new string[cols];
                            for (int j = 0; j < cols; j++)
                            {
                                values[j] = dataGridViewOut.Rows[i].Cells[j].Value.ToString();
                            }
                            writer.WriteLine(string.Join(";", values));
                        }
                    }
                    MessageBox.Show("Файл успешно сохранен!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }
    }
}
