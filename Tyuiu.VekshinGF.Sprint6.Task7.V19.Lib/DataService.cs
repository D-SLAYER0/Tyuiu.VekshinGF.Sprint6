
using tyuiu.cources.programming.interfaces.Sprint6;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Tyuiu.VekshinGF.Sprint6.Task7.V19.Lib
{
    public class DataService : ISprint6Task7V19
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, cols];

            // Загружаем данные
            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j]);
                }
            }

            // Изменяем вторую строку (индекс 1)
            if (rows >= 2)
            {
                for (int j = 0; j < cols; j++)
                {
                    // Если число кратно 2, меняем на 2
                    if (matrix[1, j] % 2 == 0)
                    {
                        matrix[1, j] = 2;
                    }
                }
            }

            return matrix;
        }
    }
}
