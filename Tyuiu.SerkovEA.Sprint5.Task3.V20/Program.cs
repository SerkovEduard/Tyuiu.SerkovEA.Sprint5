using Tyuiu.SerkovEA.Sprint5.Task3.V20.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task3.V20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task3 | V20");
            Console.WriteLine("***************************************************************************");
            string path = ds.SaveToFileTextData(3);
            Console.WriteLine("Файл: " + path);
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
