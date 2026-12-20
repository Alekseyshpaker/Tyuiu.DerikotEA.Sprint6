using Tyuiu.DerikotEA.Sprint6.Task0.V12.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task0.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int x = 3;
            double res = ds.Calculate(x);
            Assert.AreEqual(1.741, res);
        }
    }
}
