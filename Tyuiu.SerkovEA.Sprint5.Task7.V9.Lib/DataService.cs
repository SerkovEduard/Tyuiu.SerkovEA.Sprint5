using tyuiu.cources.programming.interfaces.Sprint5;
using System;
using System.IO;

namespace Tyuiu.SerkovEA.Sprint5.Task7.V9.Lib
{
    public class DataService : ISprint5Task7V9
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);
            string res = "";
            foreach (char c in text)
            {
                if (!(c >= 'A' && c <= 'Z'))
                    res += c;
            }
            string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V9.txt");
            File.WriteAllText(outPath, res);
            return outPath;
        }
    }
}
