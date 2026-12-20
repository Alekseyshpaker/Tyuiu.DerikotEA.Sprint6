using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.DerikotEA.Sprint6.Task3.V21.Lib
{
    public class DataService : ISprint6Task3V21
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int[] firstCol = new int[rows];

            for (int i = 0; i < rows; i++)
            {
                firstCol[i] = matrix[i, 0];
            }

            Array.Sort(firstCol);

            for (int i = 0; i < rows; i++)
            {
                matrix[i, 0] = firstCol[i];
            }

            return matrix;
        }
    }
}
