using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades;

namespace StudentGrades
{
    public class Course
    {
       
        
        

        //название курса

        private string name;
        public string Name
        {
            set { name = value; }
            get { return name; }
        }

        public string Description { get; set; }

        //конструктор по умолчанию
        public Course() { }

        //Ещё конструктор
        public Course(string name, string description)
        {
            {
                Name = name;
                Description = description;
            }

        }
    }
}
