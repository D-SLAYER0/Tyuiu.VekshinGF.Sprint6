using Tyuiu.VekshinGF.Sprint6.Task6.V10.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task6.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            // Создаем временный файл
            string path = Path.GetTempFileName();

            // Тестовый текст
            File.WriteAllText(path, "wow test window hello world");

            DataService ds = new DataService();
            string res = ds.CollectTextFromFile(path);

            // Ожидаемый результат: wow, window, world
            string wait = "wow window world";

            File.Delete(path);

            Assert.AreEqual(wait, res);
        }
    }
}
