using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.VekshinGF.Sprint6.Task0.V22.Lib; // Подключаем нашу библиотеку

namespace Tyuiu.VekshinGF.Sprint6.Task0.V22
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Здесь ничего писать не нужно
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Это пустой обработчик, можете его оставить или удалить
        }

        // --- ВОТ ГЛАВНЫЙ МЕТОД, КОТОРЫЙ ВЫПОЛНЯЕТ ВЫЧИСЛЕНИЯ ---
        private void buttonResult_Click(object sender, EventArgs e)
        {
            // 1. Создаем экземпляр класса из библиотеки
            DataService ds = new DataService();

            // 2. Задаем значение x по условию задачи
            int x = 2;

            // 3. Вычисляем результат
            double result = ds.Calculate(x);

            // 4. Выводим результат в TextBox (округляем до 3 знаков)
            // Если ваш TextBox называется textBox1, напишите textBox1.Text
            textBoxResult.Text = result.ToString("0.000");
        }
    }
}
}
