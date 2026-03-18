using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zkhool
{
    public class Student
    {
        public string Name { get; set; }
        public int BirthYear { get; set; }
        public string Gender { get; set; }
        public Student(string[] data)
        {

            if (data.Length == 3)
            {
                Name = data[0];
                BirthYear = int.Parse(data[1].Trim('.'));
                Gender = data[2];
            }
        }
        public Student(string name, int birthYear, string gender)
        {
            Name = name;
            BirthYear = birthYear;
            Gender = gender;
        }
        public override string ToString() => $"\nName: {Name}, BirthYear: {BirthYear}, Gender: {Gender}";
    }
}
