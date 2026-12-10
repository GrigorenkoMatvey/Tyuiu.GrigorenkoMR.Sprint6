using Tyuiu.GrigorenkoMR.Sprint6.Task2.V4.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task2.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);
            double[] expected = { -15.6, -12.35, -10.72, -8.88, -2.16, 3.25, 6.64, 10.3, 16.17, 28.1, 38.41 };

            Assert.AreEqual(expected.Length, res.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], res[i]);
            }
        }
    }
}
