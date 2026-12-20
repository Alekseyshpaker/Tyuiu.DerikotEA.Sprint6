using Tyuiu.DerikotEA.Sprint6.Task6.V22.Lib;

namespace Tyuiu.DerikotEA.Sprint6.Task6.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V22_Test.txt");
            File.WriteAllLines(path, new string[]
            {
                "Привет мир программирования",
                "Вторая строка текста",
                "Третья заключительная строка"
            });

            string res = ds.CollectTextFromFile(path);
            Assert.AreEqual("Привет Вторая Третья", res);

            if (File.Exists(path)) File.Delete(path);
        }
    }
}
