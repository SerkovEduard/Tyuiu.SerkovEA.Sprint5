using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task3.V20.Lib
{
    public class DataService : ISprint5Task3V20
    {
        public string SaveToFileTextData(int x)
        {
            double y = x / Math.Sqrt(Math.Pow(x, 2) + x);
            double res = Math.Round(y, 3);
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");
            using (BinaryWriter bw = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                bw.Write(res);
            }
            Console.WriteLine(res);
            return path;
        }
    }
}
