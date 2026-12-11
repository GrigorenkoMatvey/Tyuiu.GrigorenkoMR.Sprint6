using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task7.V24.Lib
{
    public class DataService : ISprint6Task7V24
    {
        public int[,] LoadMatrix(string path)
        {
            int[,] matrix = ReadSourceMatrix(path);
            int row = 1;

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[row, j] % 2 == 0)
                {
                    matrix[row, j] = 1;
                }
            }

            return matrix;
        }

        public int[,] GetMatrix(string path)
        {
            return LoadMatrix(path);
        }

        public int[,] ReadSourceMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string[] firstLine = lines[0].Split(';');
            int rows = lines.Length;
            int columns = firstLine.Length;
            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j]);
                }
            }

            return matrix;
        }
    }
}
