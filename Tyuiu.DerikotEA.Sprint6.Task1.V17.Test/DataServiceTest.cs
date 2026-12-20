using Tyuiu.DerikotEA.Sprint6.Task1.V17.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task1.V17.Test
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
                4.34, 4.16, 3.71, 3.27, 2.93, 2.50, 0.71, -47.61, 55.15, 45.17, 14.97
            };
            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}
