using Tyuiu.derikotea.Sprint6.Task0.V3.Lib;

namespace Tyuiu.derikotea.Sprint6.Task0.V3.Test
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
