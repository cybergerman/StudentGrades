using System.Collections.Generic;

namespace StudentGrades
{

    public class Teacher : User
    {

        //Создал виртуальное свойство, чтобы закрепить на практике
        public override UserRole Role => UserRole.Teacher;

        //Группы которые ведёт преподаватель.
        private List<Group> _taughtGroups = new List<Group>();
        public IReadOnlyList<Group> TaughtGroups => _taughtGroups;

        internal void AddTaughtGroup(Group group)
        {
            _taughtGroups.Add(group);
        }
        public Teacher(string name, string email, string password) : base(name, email, password)
        {
            //Здесь можно добавить индивидуальные поля для Teacher
        }
    }
}
