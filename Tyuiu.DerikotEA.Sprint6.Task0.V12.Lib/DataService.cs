using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.DerikotEA.Sprint6.Task0.V12.Lib
{
    public class DataService : ISprint6Task0V12
    {
        public double Calculate(int x)
        {
            return (4 * Math.Pow(x,3))/ (Math.Pow(x, 3)-1);

        }
    }
}
