using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VekshinGF.Sprint6.Task5.V24.Lib
{
    public class DataService : ISprint6Task5V24
    {
        public double[] LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            // Разделяем строку по пробелам, переносам строк и запятым
            string[] tokens = text.Split(new[] { ' ', '\n', '\r', '\t', ',' }, StringSplitOptions.RemoveEmptyEntries);

            List<double> zeros = new List<double>();

            foreach (string token in tokens)
            {
                // Заменяем запятую на точку для корректного парсинга (на случай, если в файле русский формат дробей)
                string normalized = token.Replace(',', '.');

                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    // Округляем до 3 знаков
                    double rounded = Math.Round(number, 3);

                    // Если элемент равен 0, добавляем в список
                    if (rounded == 0)
                    {
                        zeros.Add(rounded);
                    }
                }
            }

            return zeros.ToArray();
        }
    }
}
