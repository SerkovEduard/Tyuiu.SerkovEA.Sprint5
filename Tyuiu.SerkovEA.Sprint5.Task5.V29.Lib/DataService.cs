using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint5.Task5.V29.Lib
{
    public class DataService : ISprint5Task5V29
    {
        public double LoadFromDataFile(string path)
        {
            string[] tokens = File.ReadAllText(path).Split(new[] { ' ', '\n', '\r', '\t', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            double min = double.MaxValue;
            bool found = false;
            foreach (string t in tokens)
            {
                double val;
                if (double.TryParse(t.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out val))
                {
                    if (Math.Abs(val - Math.Round(val)) < 1e-9)
                    {
                        int iv = (int)Math.Round(val);
                        if (iv >= 10 && iv <= 99)
                        {
                            if (!found || iv < min) { min = iv; found = true; }
                        }
                    }
                }
            }
            return found ? Math.Round(min, 3) : 0;
        }
    }
}
