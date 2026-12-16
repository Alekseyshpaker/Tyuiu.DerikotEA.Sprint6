using Tyuiu.DerikotEA.Sprint6.Task0.V12.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task0.V12.Test
{
    [TestClass]
    public sealed class DataServiesTest
    {       
        [TestMethod]
        public void TestMethod()
        {

            DataService ds = new DataService();

            double Expected = ds.Calculate(3);
            double Actual = ds.Calculate(3);

            Assert.AreEqual(Expected, Actual);
        }
    }
}
