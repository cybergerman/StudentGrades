using System.Collections.Generic;

namespace StudentGrades
{

    public class Teacher : User
    {
        
        //Создал виртуальное свойство, чтобы закрепить на практике
        public override UserRole Role => UserRole.Teacher;

        //Группы которые ведёт преподаватель.
        public List<Group> TaughtGroups { get; set; } = new List<Group>();

        public Teacher(string name, string email, string password) : base(name, email, password)
        {
            //Здесь можно добавить индивидуальные поля для Teacher
            //
        }
        
        public Teacher() : base() { }
    }
}
