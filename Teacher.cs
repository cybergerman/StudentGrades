using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{

    public class Teacher : User
    {
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        //Создал виртуальное свойство, чтобы закрепить на практике
        public override string Role => "teacher";

        //Преподавателю можно добавить предмет, который он ведёт
        //Или сделать список(на случай если предметов несколько)

        public Teacher(string name, string email, string password) : base(name, email, password) 
        {
        //Здесь можно добавить индивидуальные поля для Teacher
        //
        }


        public Teacher() : base() { }
    }
}
