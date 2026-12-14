using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task4.V8.Lib
{
    public class DataService : ISprint5Task4V8
    {
        public double LoadFromDataFile(string path)
        {
            string content = File.ReadAllText(path).Trim().Replace(",", ".");
            double x = Convert.ToDouble(content, System.Globalization.CultureInfo.InvariantCulture);
            double y = (Math.Pow(x, 2) / Math.Sin(x)) + 3;
            return Math.Round(y, 3);
        }
    }
}
