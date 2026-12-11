using Tyuiu.VekshinGF.Sprint6.Task0.V22.Lib;
namespace namespace_Tyuiu.VekshinGF.Sprint6.Task0.V22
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
        private void buttonResult_Click_1(object sender, EventArgs e)
        {

            DataService ds = new DataService();
            int x = 2; // или берите из поля ввода: int x = Convert.ToInt32(textBoxVarX.Text);
            double result = ds.Calculate(x);

            // ЭТА СТРОКА ОТВЕЧАЕТ ЗА ВЫВОД:
            textBoxResult.Text = result.ToString("0.000");
        }

       
        }
}
