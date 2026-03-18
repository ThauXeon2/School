using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zkhool
{
    public class School
    {
        public List<Student> Student { get; set; }
        public School(List<Student> student = null)
        {
            Student = student;
            if (Student == null)
            {
                Student = new();
            }
        }
        public School()
        {
            Student = new();
        }
        public bool FireStudent(string name) => Student.Remove(Student.Find(x => x.Name == name));
        public void HireStudent(string name, int birthYear, string gender) => Student.Add(new Student(name, birthYear, gender));
        public void HireStudent(Student student) => Student.Add(student);
        public int CountStudents() => Student.Count;

    }
}
