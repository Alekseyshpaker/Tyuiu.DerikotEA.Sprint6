using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib
{
    public class DataService : ISprint6Task4V25
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double y = Math.Cos(x) + ((4.0 * x) / 2.0) - Math.Sin(x) * 3.0 * x;
                valueArray[count] = Math.Round(y, 2);
                count++;
            }

            return valueArray;
        }
    }
}
