using Tyuiu.DerikotEA.Sprint6.Task5.V15.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task5.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V15_Test.txt");
            File.WriteAllLines(path, new string[] { "-13", "2", "3.36", "7", "8.5", "5.1234" });

            double[] res = ds.LoadFromDataFile(path);
            double[] wait = new double[] { 2, 3.36, 7, 5.123 };

            CollectionAssert.AreEqual(wait, res);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
