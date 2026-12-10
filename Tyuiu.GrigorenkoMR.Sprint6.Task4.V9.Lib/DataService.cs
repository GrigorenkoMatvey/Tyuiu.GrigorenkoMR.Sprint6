using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task4.V9.Lib
{
    public class DataService : ISprint6Task4V9
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) - 2 * x;
                double value;

                if (denominator == 0)
                {
                    value = 0;
                }
                else
                {
                    value = (2 * x - 3) / denominator + 5 * x - Math.Sin(x);
                }

                result[index] = Math.Round(value, 2);
                index++;
            }

            return result;
        }
    }
}
