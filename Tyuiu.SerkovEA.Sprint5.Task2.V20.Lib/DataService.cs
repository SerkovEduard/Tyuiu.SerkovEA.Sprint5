using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task2.V20.Lib
{
    public class DataService : ISprint5Task2V20
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            using (StreamWriter sw = new StreamWriter(path))
            {
                for (int i = 0; i < rows; i++)
                {
                    string[] row = new string[cols];
                    for (int j = 0; j < cols; j++)
                    {
                        int val = matrix[i, j] > 0 ? 1 : 0;
                        row[j] = val.ToString();
                        Console.Write(val + " ");
                    }
                    Console.WriteLine();
                    sw.WriteLine(String.Join(";", row));
                }
            }
            return path;
        }
    }
}
