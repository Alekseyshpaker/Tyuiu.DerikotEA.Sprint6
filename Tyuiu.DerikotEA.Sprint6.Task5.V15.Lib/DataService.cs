using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.DerikotEA.Sprint6.Task5.V15.Lib
{
    public class DataService : ISprint6Task5V15
    {
        public int len = 0;

        public double[] LoadFromDataFile(string path)
        {
            List<double> nums = new List<double>();
            using (StreamReader reader = new StreamReader(path))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string normalized = line.Trim().Replace(',', '.');
                    double val = Math.Round(double.Parse(normalized, CultureInfo.InvariantCulture), 3);
                    nums.Add(val);
                }
            }

            len = nums.Count;
            double[] res = nums.Where(val => val >= 2 && val <= 7).ToArray();
            return res;
        }
    }
}
