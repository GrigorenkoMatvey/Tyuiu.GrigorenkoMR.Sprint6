using Tyuiu.GrigorenkoMR.Sprint6.Task3.V8.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task3.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[,] matrix =
            {
                { -10, 10, -7, 19, 6 },
                { 15, -13, -19, 9, 1 },
                { -20, -15, -6, 8, -4 },
                { 10, 18, -5, 9, -6 },
                { 16, -10, 4, 15, 16 }
            };
            int[,] expected =
            {
                { -10, 10, -7, 19, 6 },
                { 15, -13, -19, 9, 1 },
                { -20, -15, -6, 8, -4 },
                { 0, 0, -5, 9, 0 },
                { 16, -10, 4, 15, 16 }
            };

            int[,] res = ds.Calculate(matrix);

            Assert.AreEqual(expected.GetLength(0), res.GetLength(0));
            Assert.AreEqual(expected.GetLength(1), res.GetLength(1));

            for (int i = 0; i < expected.GetLength(0); i++)
            {
                for (int j = 0; j < expected.GetLength(1); j++)
                {
                    Assert.AreEqual(expected[i, j], res[i, j]);
                }
            }
        }
    }
}
