using System.Collections.Generic;

namespace StudentGrades
{
    public class GradeList
    {

        private Dictionary<Student, Dictionary<Group, List<int>>> grades = new Dictionary<Student, Dictionary<Group, List<int>>>();

        public void AddGrade(Student student, Group group, int grade)
        {
            //Если студента ещё нет в словаре
            //Создаем новую запись студента
            //Создаем новый словарь
            if (!grades.ContainsKey(student))
            {
                grades[student] = new Dictionary<Group, List<int>>();
            }
            //Студент есть, но оценки по предмету ещё не выставлялись
            if (!grades[student].ContainsKey(group))
            {
                //Создаем запись предмета, привязанную к студенту
                grades[student][group] = new List<int>();
            }
            grades[student][group].Add(grade);
        }

        public List<int> GetGrades(Student student, Group group)
        {
            //
            if (grades.TryGetValue(student, out var studentGrades) && studentGrades.TryGetValue(group, out var gradeList))
            {
                //Возвращаем копию списка оценок
                return new List<int>(gradeList);
            }
            //Создаем новый список, если его не было
            return new List<int>();
        }
    }
}
