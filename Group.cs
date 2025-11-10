using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Video17_Student_Group
{
    public class Group
    {
        public string Name { get; set; }
        private static int _id = 1;
        public int Id { get; set; }
        private List<Student> _students;
        public Group(string name)
        {
            Name = name;
            Id = _id;
            _id++;
            _students = new List<Student>();
        }

        public void DeleteStudent(Student student)
        {
            _students.Remove(student);
        }

        public void AddStudent(Student student)
        {
            _students.Add(student);
        }

        public void UpdateStudent(Student student, string name, string surname)
        {
            foreach (var item in _students)
            {
                if (item.Id == student.Id)
                {
                    item.Name = name;
                    item.Surname = surname;
                    break;
                }
            }
        }

        public List<Student> GetAllStudent() => _students;


        public override string ToString() // Janrlarin adini yazmaq ucun yoxsa bele gorunur => Video16_Library.Group
        {
            return Name;
        }
    }
}