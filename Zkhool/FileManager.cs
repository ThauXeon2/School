using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zkhool
{
    public class FileManager
    {
        public static School ReadFile(string filePath)
        {
            List<Student> lines = new();
            foreach (var line in File.ReadLines(filePath, Encoding.UTF8).Skip(1))
            {
                try
                {
                    string[] part = line.Split(';');
                    lines.Add(new Student(part));

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Hiba a fájl olvasása közben: {ex.Message}");
                }
            }
            School school = new(lines);
            return school;
        }
    }
}
