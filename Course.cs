using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{
    public class Course
    {
        /*Подумать таким образом:
         * Размышляя об архитектуре,
         * задай себе эти вопросы:
         1) Что связано с этим классом?(Course)
        2) Что точно должно находиться внутри него?
        3) Что под вопросом должно находиться в этом классе?
        4) А если не в этом классе, то в каком?
        
         */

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
