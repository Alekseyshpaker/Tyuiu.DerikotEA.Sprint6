using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.DerikotEA.Sprint6.Task2.V27.Lib
{
    public class DataService : ISprint6Task2V27
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denom = Math.Cos(x) - 2 * x;
                if (denom == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = ((2 * x - 3) / denom) + 5 * x - Math.Sin(x);
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
