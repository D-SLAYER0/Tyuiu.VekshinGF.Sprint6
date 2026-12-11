using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VekshinGF.Sprint6.Task3.V12.Lib
{
    public class DataService : ISprint6Task3V12
    {
        public int[,] Calculate(int[,] matrix)
        {
            // Проходим только по первой строке (индекс 0)
            // matrix.GetLength(1) возвращает количество столбцов (5)
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                // Проверяем на четность (остаток от деления на 2 равен 0)
                if (matrix[0, j] % 2 == 0)
                {
                    matrix[0, j] = 0;
                }
            }

            // Возвращаем измененную матрицу
            return matrix;
        }
    }
}
