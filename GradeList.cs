using System.Collections.Generic;

namespace StudentGrades
{
    /// <summary>
    /// Логика работы с оценками студентов.
    /// </summary>
    public class GradeList
    {

        private Dictionary<Student, Dictionary<Group, List<int>>> _grades = new Dictionary<Student, Dictionary<Group, List<int>>>();
        
        /// <summary>
        /// Добавить оценку студенту группы.
        /// </summary>
        public void AddGrade(Student student, Group group, int grade)
        {
            //Если студента ещё нет в словаре.
            //Создаем новую запись студента.
            //Создаем новый словарь.
            if (!_grades.ContainsKey(student))
            {
                _grades[student] = new Dictionary<Group, List<int>>();
            }
            //Студент есть, но оценки по предмету ещё не выставлялись.
            if (!_grades[student].ContainsKey(group))
            {
                //Создаем запись предмета, привязанную к студенту.
                _grades[student][group] = new List<int>();
            }
            _grades[student][group].Add(grade);
        }

        /// <summary>
        /// Получить оценки студента по предмету.
        /// </summary>
        /// <returns>Копия списка оценок или новый список.</returns>
        public List<int> GetGrades(Student student, Group group)
        {
            if (_grades.TryGetValue(student, out var studentGrades) && studentGrades.TryGetValue(group, out var gradeList))
            {
                //Возвращаем копию списка оценок.
                return new List<int>(gradeList);
            }
            //Создаем новый список, если его не было.
            return new List<int>();
        }
    }
}
