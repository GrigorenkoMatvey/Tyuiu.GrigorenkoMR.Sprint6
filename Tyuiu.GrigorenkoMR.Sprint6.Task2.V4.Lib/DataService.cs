using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task2.V4.Lib
{
    public class DataService : ISprint6Task2V4
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) + 2;
                double value;

                if (denominator == 0)
                {
                    value = 0;
                }
                else
                {
                    value = (5 * x + 2.5) / denominator + 2 * x + 2;
                }

                result[index] = Math.Round(value, 2);
                index++;
            }

            return result;
        }
    }
}
