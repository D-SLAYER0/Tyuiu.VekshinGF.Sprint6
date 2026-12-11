using Tyuiu.VekshinGF.Sprint6.Task0.V22.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task0.V22.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            // Заданное x
            int x = 2;

            // Ожидаемый результат: F(2) = 0.7 * 2^3 + 1.52 * 2^2 = 5.6 + 6.08 = 11.68
            double wait = 11.68;

            // Полученный результат
            double res = ds.Calculate(x);

            // Проверка совпадения
            Assert.AreEqual(wait, res);
        }
    }
}
