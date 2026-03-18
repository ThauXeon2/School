namespace Zkhool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            School school = FileManager.ReadFile("students.csv");
            foreach(var item in school.Student)
            {
                Console.WriteLine(item);
            }
        }
    }
}
