using Tyuiu.SerkovEA.Sprint5.Task1.V19.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task1.V19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task1 | V19");
            Console.WriteLine("***************************************************************************");
            string path = ds.SaveToFileTextData(-5, 5);
            Console.WriteLine("Файл: " + path);
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
