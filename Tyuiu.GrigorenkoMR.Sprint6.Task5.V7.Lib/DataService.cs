using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task5.V7.Lib
{
    public class DataService : ISprint6Task5V7
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            double[] data = new double[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                data[i] = double.Parse(lines[i].Replace(',', '.'), CultureInfo.InvariantCulture);
            }

            int count = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] > 5)
                {
                    count++;
                }
            }

            double[] result = new double[count];
            int index = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] > 5)
                {
                    result[index] = Math.Round(data[i], 3);
                    index++;
                }
            }

            return result;
        }
    }
}
