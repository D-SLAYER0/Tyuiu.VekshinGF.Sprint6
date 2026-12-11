using Tyuiu.VekshinGF.Sprint6.Task2.V23.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task2.V23.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            // Проверяем длину массива (11 элементов: от -5 до 5)
            Assert.AreEqual(11, res.Length);

            // Проверим значение при x = 1 (где должно сработать деление на ноль)
            // Индекс элемента x=1 равен 6 (так как массив начинается с -5)
            Assert.AreEqual(0, res[6]);
        }
    }
}
