using System.Collections.Generic;

namespace StudentGrades
{
    /// <summary>
    /// Студент, ученик. Основной пользователь системы.
    /// Записывается в группы, смотрит свои оценки.
    /// </summary>
    public class Student : User
    {        
        /// <summary>
        /// Роль.
        /// </summary>
        public override UserRole Role => UserRole.Student;
        
        /// <summary>
        /// Пользовательский конструктор, наследуемый от User.
        /// </summary>
        /// <param name="name">Имя пользователя.</param>
        /// <param name="email">email пользователя</param>
        /// <param name="password">Пароль пользователя.</param>
        public Student(string name, string email, string password, int? id = null)
            : base(name, email, password,id)
        {
            // Если у Student есть свои поля, их можно инициализировать здесь
        }
        
        private List<Group> _groups = new List<Group>();

        /// <summary>
        /// Список групп(предметов) в которых студент учится.
        /// </summary>
        public IReadOnlyList<Group> Groups => _groups.AsReadOnly();

        /// <summary>
        /// Связывание студента с группой.
        /// Добавление группы в список групп, в которых студент учится.
        /// </summary>
        /// <param name="group">Группа в которую зачисляется студент</param>
        internal void AddGroup(Group group)
        {
            _groups.Add(group);
        }
    }
}
