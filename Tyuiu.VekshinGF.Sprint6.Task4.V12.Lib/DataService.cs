using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VekshinGF.Sprint6.Task4.V12.Lib
{
    public class DataService : ISprint6Task4V12
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            // Вычисляем длину массива (от -5 до 5 с шагом 1 = 11 элементов)
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                // Проверка на деление на ноль (3x + 0.5 == 0)
                if (3 * x + 0.5 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    // Формула: F(x) = sin(x) + 2 / (3x + 0.5) - 2 * cos(x) * 2x
                    double result = Math.Sin(x) + 2 / (3 * x + 0.5) - 2 * Math.Cos(x) * 2 * x;

                    // Округляем до 2 знаков после запятой
                    valueArray[count] = Math.Round(result, 2);
                }
                count++;
            }
            return valueArray;
        }
    }
}
