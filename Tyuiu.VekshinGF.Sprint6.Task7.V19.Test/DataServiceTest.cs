using Tyuiu.VekshinGF.Sprint6.Task7.V19.Lib;
namespace Tyuiu.VekshinGF.Sprint6.Task7.V19.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            string path = Path.GetTempFileName();

            // Записываем тестовую матрицу 3x3 (разделитель - точка с запятой)
            // 1 2 3
            // 4 5 6
            // 7 8 9
            File.WriteAllText(path, "1;2;3\n4;5;6\n7;8;9");

            DataService ds = new DataService();
            int[,] res = ds.GetMatrix(path);

            // Проверяем размерность
            Assert.AreEqual(3, res.GetLength(0));
            Assert.AreEqual(3, res.GetLength(1));

            // Проверяем первую строку (должна остаться без изменений)
            Assert.AreEqual(1, res[0, 0]);
            Assert.AreEqual(2, res[0, 1]);
            Assert.AreEqual(3, res[0, 2]);

            // Проверяем вторую строку (четные 4 и 6 должны стать 2, нечетное 5 остается)
            Assert.AreEqual(2, res[1, 0]); // было 4
            Assert.AreEqual(5, res[1, 1]); // было 5
            Assert.AreEqual(2, res[1, 2]); // было 6

            // Проверяем третью строку (без изменений)
            Assert.AreEqual(7, res[2, 0]);

            File.Delete(path);
        }
    }
}
