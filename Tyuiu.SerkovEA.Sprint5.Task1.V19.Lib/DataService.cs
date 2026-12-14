using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;
using System.Globalization;

namespace Tyuiu.SerkovEA.Sprint5.Task1.V19.Lib
{
    public class DataService : ISprint5Task1V19
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask1.txt");
            using (StreamWriter sw = new StreamWriter(path))
            {
                for (int x = startValue; x <= stopValue; x++)
                {
                    double den = 3 * x + 0.5;
                    double res = den == 0 ? 0 : Math.Round(Math.Sin(x) + 2.0 / den - 2 * Math.Cos(x) * 2 * x, 2);
                    string line = String.Format(CultureInfo.InvariantCulture, "|{0,5} | {1,8} |", x, res);
                    Console.WriteLine(line);
                    sw.WriteLine(line);
                }
            }
            return path;
        }
    }
}
