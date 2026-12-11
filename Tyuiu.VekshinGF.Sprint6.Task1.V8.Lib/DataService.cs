using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VekshinGF.Sprint6.Task1.V8.Lib
{
    public class DataService : ISprint6Task1V8
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            // Вычисляем длину массива (количество точек)
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];

            int count = 0;
            // Проходим по всему диапазону от startValue до stopValue
            for (int x = startValue; x <= stopValue; x++)
            {
                // Проверка на деление на ноль (x - 0.4 = 0)
                if (x - 0.4 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    // F(x) = cos(x) / (x - 0.4) + sin(x) * 8 * x + 2
                    // Обязательно приводим x к double (или пишем 8.0), чтобы не было целочисленного деления
                    double result = Math.Cos(x) / (x - 0.4) + Math.Sin(x) * 8.0 * x + 2;

                    // Округляем результат до 2 знаков после запятой
                    valueArray[count] = Math.Round(result, 2);
                }
                count++;
            }
            return valueArray;
        }
    }
}
