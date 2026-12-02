using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentGrades
{
    /// <summary>
    /// Преподаватель. Основной пользователь системы.
    /// Выставляет оценки студентам своей группы. 
    /// </summary>
    public class Teacher : User
    {
        /// <summary>
        /// Роль.
        /// </summary>
        public override UserRole Role => UserRole.Teacher;

        private List<Group> _taughtGroups = new List<Group>();
        /// <summary>
        /// Группы, которые ведёт преподаватель.
        /// </summary>
        public IReadOnlyList<Group> TaughtGroups => _taughtGroups.AsReadOnly();

        /// <summary>
        /// Специализации преподавателя (определяет список доступных курсов)
        /// </summary>
        public List<string> Specializations { get; private set; }

        /// <summary>
        /// Связать преподавателя со списком групп,
        /// в которых он преподает.
        /// </summary>
        /// <param name="group">Группа, которую ведёт преподаватель.</param>
        internal void AddTaughtGroup(Group group)
        {
            _taughtGroups.Add(group);
        }

        /// <summary>
        /// Добавить специализацию преподавателю
        /// </summary>
        /// <param name="spec">Предлагаемая специализация. Не должна дублироваться</param>
        internal void AddSpecialization(string spec)
        {
            if(!Specializations.Contains(spec, StringComparer.OrdinalIgnoreCase))
            {
                Specializations.Add(spec);
            }
        }

        /// <summary>
        /// Пользовательский конструктор, наследуемый от User.
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="email">email</param>
        /// <param name="password">Пароль</param>
        /// <param name="id">Id для загрузки</param>
        /// <param name="specializations">Специализации преподавателя</param>
        public Teacher(string name, string email, string password, List<string> specializations, int? id = null)
            : base(name, email, password, id)
        {
            Specializations = specializations ?? new List<string>();
        }
    }
}
