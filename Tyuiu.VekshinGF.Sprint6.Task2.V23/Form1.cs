using System;
using System.Windows.Forms;
using Tyuiu.VekshinGF.Sprint6.Task2.V23.Lib;

namespace Tyuiu.VekshinGF.Sprint6.Task2.V23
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

            int startValue = -5;
            int stopValue = 5;

            // Получаем массив значений
            double[] res = ds.GetMassFunction(startValue, stopValue);

            // Настраиваем DataGridView (очищаем перед заполнением)
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            // Создаем колонки
            dataGridView1.Columns.Add("X", "X");
            dataGridView1.Columns.Add("F", "F(x)");

            // Заполняем таблицу
            int x = startValue;
            for (int i = 0; i < res.Length; i++)
            {
                dataGridView1.Rows.Add(x, res[i]);
                x++;
            }
        }

        // Кнопка "Справка" (если она есть в шаблоне)
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа табулирует функцию F(x) на заданном отрезке.\n" +
                            "Значения выводятся в DataGridView.\n\n" +
                            "Выполнил: Векшин Г. Ф.", "Справка");
        }
    }
}