using Tyuiu.VekshinGF.Sprint6.Task5.V24.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task5.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.GetTempFileName();

            // Записываем тестовые данные (1.5, 0, -2.3, 0.0, 4)
            File.WriteAllText(path, "1.5 0 -2.3 0.0 4");

            DataService ds = new DataService();
            double[] res = ds.LoadFromDataFile(path);

            // Проверяем, что нашли ровно два нуля
            Assert.AreEqual(2, res.Length);
            Assert.AreEqual(0, res[0]);
            Assert.AreEqual(0, res[1]);

            // Удаляем временный файл
            File.Delete(path);
        }
    }
}
