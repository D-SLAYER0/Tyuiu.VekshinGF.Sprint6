using Tyuiu.VekshinGF.Sprint6.Task1.V8.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task1.V8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void buttonResult_Click(object sender, EventArgs e)
        {
            // Проверяем, ввел ли пользователь числа, иначе выдаем ошибку
            if (textBoxStart.Text == "" || textBoxStop.Text == "")
            {
                MessageBox.Show("Введите стартовое и конечное значение!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DataService ds = new DataService();

            // Берем значения из полей ввода
            int startValue = Convert.ToInt32(textBoxStart.Text);
            int stopValue = Convert.ToInt32(textBoxStop.Text);

            // Получаем массив результатов
            double[] res = ds.GetMassFunction(startValue, stopValue);

            // Очищаем поле вывода
            textBoxResult.Clear();

            // Выводим таблицу
            textBoxResult.AppendText("+----------+------------------+\r\n");
            textBoxResult.AppendText("|    X     |      F(x)        |\r\n");
            textBoxResult.AppendText("+----------+------------------+\r\n");

            int x = startValue;
            for (int i = 0; i < res.Length; i++)
            {
                // Форматируем вывод, чтобы всё было ровно
                textBoxResult.AppendText($"| {x,8} | {res[i],16} |\r\n");
                x++;
            }
            textBoxResult.AppendText("+----------+------------------+\r\n");
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа табулирует функцию F(x) на заданном отрезке." +
                "\nВведите начальное и конечное значение X (целые числа) и нажмите 'Выполнить'." +
                "\n\nВыполнил: Векшин Г. Ф.", "Справка");
        }
    }
}
