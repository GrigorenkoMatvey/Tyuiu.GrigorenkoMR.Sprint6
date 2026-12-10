using System.IO;
using Tyuiu.GrigorenkoMR.Sprint6.Task5.V7.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task5.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new string[] { "-13", "-19", "-9,82", "13", "11,49", "-9,71", "3,36", "10", "14,52", "16", "13,66", "0,48", "4,13", "-0,11", "19", "-17,36", "11", "11,28", "-12", "-12,35" });

            double[] res = ds.LoadFromDataFile(tempPath);
            double[] expected = { 13, 11.49, 10, 14.52, 16, 13.66, 19, 11, 11.28 };

            Assert.AreEqual(expected.Length, res.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], res[i]);
            }

            File.Delete(tempPath);
        }
    }
}
