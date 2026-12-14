using Tyuiu.SerkovEA.Sprint5.Task7.V9.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task7.V9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task7 | V9");
            Console.WriteLine("***************************************************************************");
            string path = @"C:\DataSprint5\InPutDataFileTask7V9.txt";
            if (!File.Exists(path)) File.WriteAllText(path, "HelloWorld123");
            Console.WriteLine("Файл результата: " + ds.LoadDataAndSave(path));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
