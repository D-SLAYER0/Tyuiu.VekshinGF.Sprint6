using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VekshinGF.Sprint6.Task6.V10.Lib
{
    public class DataService : ISprint6Task6V10
    {
        public string CollectTextFromFile(string path)
        {
            if (!File.Exists(path))
                return "";

            string text = File.ReadAllText(path);

            // Разделяем текст на слова (разделители: пробелы, знаки препинания, переносы строк)
            string[] words = Regex.Split(text, @"[\s\p{P}]+", RegexOptions.IgnoreCase);

            List<string> resultWords = new List<string>();

            foreach (string word in words)
            {
                // Проверяем, содержит ли слово букву 'w' или 'W'
                if (word.Contains("w") || word.Contains("W"))
                {
                    if (word.Trim().Length > 0)
                    {
                        resultWords.Add(word);
                    }
                }
            }

            // Объединяем найденные слова в одну строку через пробел
            return string.Join(" ", resultWords);
        }
    }
}
