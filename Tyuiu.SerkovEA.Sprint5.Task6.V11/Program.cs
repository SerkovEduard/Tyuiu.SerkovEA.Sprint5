using Tyuiu.SerkovEA.Sprint5.Task6.V11.Lib;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task6.V11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5 | Task6 | V11");
            Console.WriteLine("***************************************************************************");
            string path = @"C:\DataSprint5\InPutDataFileTask6V11.txt";
            if (!File.Exists(path)) File.WriteAllText(path, "Кошка Собака Слон Жираф Бегемот Игуана Ягуар");
            Console.WriteLine("Результат: " + ds.LoadFromDataFile(path));
            Console.WriteLine("***************************************************************************");
            Console.ReadKey();
        }
    }
}
