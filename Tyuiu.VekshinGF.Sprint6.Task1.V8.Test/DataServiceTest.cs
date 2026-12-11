using Tyuiu.VekshinGF.Sprint6.Task1.V8.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task1.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            // Проверяем, что размер массива правильный (от -5 до 5 это 11 чисел: -5, -4, -3, -2, -1, 0, 1, 2, 3, 4, 5)
            Assert.AreEqual(11, res.Length);

            // Проверим значение при x = 0 (это 6-й элемент массива, индекс 5)
            // F(0) = cos(0) / (0 - 0.4) + sin(0) * 8 * 0 + 2 = 1 / -0.4 + 0 + 2 = -2.5 + 2 = -0.5
            Assert.AreEqual(-0.5, res[5]);
        }
    }
}
