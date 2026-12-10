using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task3.V8.Lib
{
    public class DataService : ISprint6Task3V8
    {
        public int[,] Calculate(int[,] matrix)
        {
            int row = 3;

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[row, j] % 2 == 0)
                {
                    matrix[row, j] = 0;
                }
            }

            return matrix;
        }
    }
}
