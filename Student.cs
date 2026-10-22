using System.Collections.Generic;

namespace StudentGrades
{
    public class Student : User
    {
        //Создал виртуальное свойство, чтобы закрепить на практике
        public override UserRole Role => UserRole.Student;
        //Конструктор с параметрами - передает их в базовый класс
        public Student(string name, string email, string password)
            : base(name, email, password)
        {
            // Если у Student есть свои поля, их можно инициализировать здесь
        }
        //список групп(предметов) в которых студент учится
        private List<Group> _groups  = new List<Group>();
        public IReadOnlyList<Group> Groups => _groups;
        internal void AddGroup(Group group)
        {
            _groups.Add(group);
        }
    }
}
