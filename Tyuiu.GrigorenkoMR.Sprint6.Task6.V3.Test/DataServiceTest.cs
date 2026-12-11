using System.IO;
using Tyuiu.GrigorenkoMR.Sprint6.Task6.V3.Lib;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task6.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new string[]
            {
                "GzTsc rdRibhX swrfhvUjC NSRnNINXl",
                " ELHLVt AucHJjziZ aQsI U raHsMtQF",
                "EgQpG yhOkcN dsE jiUFMDjMsEervIz",
                "jojh Aj ZujmucpYQE dOo QybRwHOetJ",
                "ziwVyU odBBKi WNcOobILAM USuVFcGp"
            });

            string res = ds.CollectTextFromFile(tempPath);
            string expected = "rdRibhX swrfhvUjC raHsMtQF jiUFMDjMsEervIz";

            Assert.AreEqual(expected, res);

            File.Delete(tempPath);
        }
    }
}
