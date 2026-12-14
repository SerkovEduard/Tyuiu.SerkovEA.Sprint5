using Tyuiu.SerkovEA.Sprint5.Task5.V29.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task5.V29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task5 | V29");
            Console.WriteLine("***************************************************************************");
            string path = @"C:\DataSprint5\InPutDataFileTask5V29.txt";
            if (!File.Exists(path)) File.WriteAllText(path, "5 12 105 33 7");
            Console.WriteLine("Результат: " + ds.LoadFromDataFile(path));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
