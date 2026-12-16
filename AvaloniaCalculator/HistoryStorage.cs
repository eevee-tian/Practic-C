using System;
using System.IO;

namespace AvaloniaCalculator
{
    public class HistoryStorage
    {
        private string _filePath = "history.txt";

        public void SaveRecord(string record)
        {
            File.AppendAllText(_filePath, record + Environment.NewLine);
        }

        public string[] LoadHistory()
        {
            if (File.Exists(_filePath))
            {
                return File.ReadAllLines(_filePath);
            }
            else { return Array.Empty<string>(); } 

        }
            }
}