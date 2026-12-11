using Tyuiu.VekshinGF.Sprint6.Task3.V12.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task3.V12.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();

            int[,] matrix = new int[,]
            {
                { -6, -13, -1, -7, 10 }, // -6 и 10 четные, должны стать 0
                { 14, -18, 18, 1, 11 }
            };

            int[,] res = ds.Calculate(matrix);

            // Проверяем, что четные числа в первой строке заменились на 0
            Assert.AreEqual(0, res[0, 0]);
            Assert.AreEqual(0, res[0, 4]);

            // Проверяем, что нечетные числа остались прежними
            Assert.AreEqual(-13, res[0, 1]);

            // Проверяем, что вторая строка не изменилась
            Assert.AreEqual(14, res[1, 0]);
        }
    }
}
