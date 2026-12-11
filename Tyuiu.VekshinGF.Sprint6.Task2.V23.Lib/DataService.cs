using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VekshinGF.Sprint6.Task2.V23.Lib
{
    public class DataService : ISprint6Task2V23
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            // Вычисляем длину массива
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                // Проверка деления на ноль (2x - 2 = 0)
                if (2 * x - 2 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    // Формула: F(x) = 4 - 2x + (2 + cos(x)) / (2x - 2)
                    double result = 4 - 2 * x + (2 + Math.Cos(x)) / (2.0 * x - 2);

                    // Округляем до 2 знаков
                    valueArray[count] = Math.Round(result, 2);
                }
                count++;
            }
            return valueArray;
        }
    }
}
