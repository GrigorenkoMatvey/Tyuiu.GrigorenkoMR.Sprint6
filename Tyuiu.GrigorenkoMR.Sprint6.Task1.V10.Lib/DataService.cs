using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task1.V10.Lib
{
    public class DataService : ISprint6Task1V10
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x + 0.5;
                double value;

                if (denominator == 0)
                {
                    value = 0;
                }
                else
                {
                    value = Math.Sin(x) + 2 / denominator - 2 * Math.Cos(x) * 2 * x;
                }

                result[index] = Math.Round(value, 2);
                index++;
            }

            return result;
        }
    }
}
