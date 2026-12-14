using Tyuiu.SerkovEA.Sprint5.Task2.V20.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task2.V20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task2 | V20");
            Console.WriteLine("***************************************************************************");
            int[,] m = { { 5, -5, -1 }, { -4, 2, -4 }, { -7, 1, 4 } };
            string path = ds.SaveToFileTextData(m);
            Console.WriteLine("Файл: " + path);
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
