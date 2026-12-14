using Tyuiu.SerkovEA.Sprint5.Task4.V8.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task4.V8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task4 | V8");
            Console.WriteLine("***************************************************************************");
            string path = @"C:\DataSprint5\InPutDataFileTask4V8.txt";
            if (!File.Exists(path)) File.WriteAllText(path, "2,5");
            Console.WriteLine("Результат: " + ds.LoadFromDataFile(path));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
