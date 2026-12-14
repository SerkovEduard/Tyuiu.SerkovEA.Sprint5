using Tyuiu.SerkovEA.Sprint5.Task0.V14.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task0.V14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task0 | V14");
            Console.WriteLine("***************************************************************************");
            string path = ds.SaveToFileTextData(3);
            Console.WriteLine("Результат: " + File.ReadAllText(path));
            Console.WriteLine("Файл: " + path);
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
