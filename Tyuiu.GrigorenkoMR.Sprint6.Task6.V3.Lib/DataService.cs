using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.GrigorenkoMR.Sprint6.Task6.V3.Lib
{
    public class DataService : ISprint6Task6V3
    {
        public string CollectTextFromFile(string path)
        {
            string text = File.ReadAllText(path);
            char[] separators = new char[] { ' ', '\t', '\r', '\n' };
            string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            string result = "";
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Contains("r"))
                {
                    if (result != "")
                    {
                        result = result + " ";
                    }
                    result = result + words[i];
                }
            }

            return result;
        }
    }
}
