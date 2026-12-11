using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VekshinGF.Sprint6.Task0.V22.Lib
{
    public class DataService : ISprint6Task0V22
    {
        public double Calculate(int x)
        {
            // Вычисляем значение по формуле: F(x) = 0.7 * x^3 + 1.52 * x^2
            double result = 0.7 * Math.Pow(x, 3) + 1.52 * Math.Pow(x, 2);

            // Округляем результат до 3 знаков после запятой и возвращаем
            return Math.Round(result, 3);
        }
    }
}
