using System.IO;
using Tyuiu.GrigorenkoMR.Sprint6.Task7.V24.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task7.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private string CreateInputFile()
        {
            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new string[]
            {
                "-19;-4;13;-11;-15;5;-12;20;3;-19",
                "-17;-8;5;14;-10;14;6;-10;16;-5",
                "11;-11;-10;16;18;13;-17;-13;1;4",
                "2;-1;-17;16;4;-1;20;18;-5;-2",
                "-17;-13;2;-12;4;-16;10;-16;2;-7",
                "-6;4;-3;2;-4;2;-10;3;5;-19",
                "11;7;20;-19;1;18;-3;-18;2;11",
                "15;-14;-11;17;18;-18;2;18;19;1",
                "-1;-12;-5;10;18;13;9;3;-8;16",
                "9;-20;-12;9;15;-1;3;-11;6;-4"
            });
            return tempPath;
        }

        private void CheckResult(int[,] res)
        {
            Assert.AreEqual(10, res.GetLength(0));
            Assert.AreEqual(10, res.GetLength(1));
            Assert.AreEqual(-19, res[0, 0]);
            Assert.AreEqual(-4, res[0, 1]);
            Assert.AreEqual(20, res[0, 7]);
            Assert.AreEqual(-17, res[1, 0]);
            Assert.AreEqual(1, res[1, 1]);
            Assert.AreEqual(5, res[1, 2]);
            Assert.AreEqual(1, res[1, 3]);
            Assert.AreEqual(1, res[1, 4]);
            Assert.AreEqual(1, res[1, 5]);
            Assert.AreEqual(1, res[1, 6]);
            Assert.AreEqual(1, res[1, 7]);
            Assert.AreEqual(1, res[1, 8]);
            Assert.AreEqual(-5, res[1, 9]);
            Assert.AreEqual(-10, res[2, 2]);
            Assert.AreEqual(16, res[2, 3]);
            Assert.AreEqual(6, res[9, 8]);
            Assert.AreEqual(-4, res[9, 9]);
        }

        [TestMethod]
        public void ValidLoadMatrix()
        {
            DataService ds = new DataService();
            string tempPath = CreateInputFile();

            int[,] res = ds.LoadMatrix(tempPath);
            CheckResult(res);

            File.Delete(tempPath);
        }

        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            string tempPath = CreateInputFile();

            int[,] res = ds.GetMatrix(tempPath);
            CheckResult(res);

            File.Delete(tempPath);
        }
    }
}
