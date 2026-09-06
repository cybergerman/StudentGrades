using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{
    public class GradeList
    {
        //TODO 
        /*
         * 1. Полностью перенести логику словаря оценок из Students в класс GradeList.
         
         */

        /* Внутри методов класса мы можем работать с его полями
         * даже не передавая его в качестве аргументов
         * 
         
         
         */
        private Dictionary<Student, Dictionary<Group, List<int>>> grades = new Dictionary<Student, Dictionary<Group, List<int>>>();




        public void AddGrade(Student student, Group group, int grade)//?может оценка не будет аргументом, а будет выставляться внутри метода??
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

            //добавить цикл while
            //добавление оценки внутри.
            grades[student][group].Add(grade);


        }

        public List<int> GetGrades(Student student, Group group)
        { 
        
            if(grades.TryGetValue(student, out var studentGrades)&& studentGrades.TryGetValue(group, out var gradeList))
            {
                return gradeList;
            }
            return new List<int>();
        }
    }
}
