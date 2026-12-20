using Tyuiu.DerikotEA.Sprint6.Task4.V25.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task4.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;
            double[] valueWaitArray = new double[11]
            {
                -24.10, -17.74, -8.26, 2.31, 0.01, 1.00, 0.01, -0.89, -8.26, -0.34, 25.35
            };
            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
