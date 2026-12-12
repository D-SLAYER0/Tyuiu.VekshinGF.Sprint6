using Tyuiu.VekshinGF.Sprint6.Task6.V10.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Tyuiu.VekshinGF.Sprint6.Task6.V10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Выберите файл с данными";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Считываем весь текст файла и помещаем в левое поле
                    string text = File.ReadAllText(openFileDialog.FileName);
                    textBoxIn.Text = text;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка");
                }
            }
        }

        private void buttonResult_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            if (string.IsNullOrWhiteSpace(textBoxIn.Text))
            {
                MessageBox.Show("Сначала загрузите текст из файла!", "Ошибка");
                return;
            }

            // Поскольку у нас нет пути к файлу (он мог быть изменен вручную в TextBox),
            // запишем текущий текст во временный файл, чтобы библиотека его прочитала,
            // либо упростим задачу и просто передадим текст.
            // Но по условию мы загружаем файл. Если мы просто загрузили файл, мы можем 
            // использовать сам путь. Предположим, мы берем текст прямо из левого поля:

            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, textBoxIn.Text);

            string result = ds.CollectTextFromFile(tempPath);

            File.Delete(tempPath);

            // Выводим результат в правый TextBox
            textBoxOut.Text = result;
        }
    }
}
