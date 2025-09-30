using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentSystem.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public string Birthday { get; set; }
        public List<StudentCourse> StudentCourses { get; set; }
        public List<Homework> Homeworks { get; set; } 


    }
}
