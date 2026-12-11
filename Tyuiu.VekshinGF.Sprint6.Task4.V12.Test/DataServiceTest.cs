using Tyuiu.VekshinGF.Sprint6.Task4.V12.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task4.V12.Test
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

            // Проверяем длину массива (11 элементов)
            Assert.AreEqual(11, res.Length);

            // Проверим значение при x = 0 (индекс 5)
            // F(0) = sin(0) + 2/(0.5) - 2*cos(0)*0 = 0 + 4 - 0 = 4
            Assert.AreEqual(4, res[5]);
        }
    }
}
