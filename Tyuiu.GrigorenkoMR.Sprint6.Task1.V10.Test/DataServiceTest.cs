using Tyuiu.GrigorenkoMR.Sprint6.Task1.V10.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task1.V10.Test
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
            double[] expected = { 6.49, -9.88, -12.26, -4.6, 0.52, 4, -0.75, 4.55, 12.23, 9.86, -6.5 };

            Assert.AreEqual(expected.Length, res.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], res[i]);
            }
        }
    }
}
