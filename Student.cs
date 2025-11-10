using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Video17_Student_Group
{
    public class Student
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Id { get; set; }
        private static int _id = 1;
        public Student(string name, string surname)
        {
            Name = name;
            Surname = surname;
            Id = _id;
            _id++;
        }
        public override string ToString()
        {
            return $"{Name} {Surname}";
        }
    }
}