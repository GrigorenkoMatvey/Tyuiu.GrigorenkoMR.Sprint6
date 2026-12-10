using Tyuiu.GrigorenkoMR.Sprint6.Task0.V11.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task0.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int x = 2;

            double res = ds.Calculate(x);
            double expected = 18.4;

            Assert.AreEqual(expected, res);
        }
    }
}
