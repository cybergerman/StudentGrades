using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades
{
    /// <summary>
    /// Меню студента: оценки и запись на курсы
    /// </summary>
    internal class StudentMenu
    {
        private readonly School _school;

        public StudentMenu(School school)
        {
            _school = school;
        }

        public void Show(Student student)
        {
            Console.Clear();
            Console.WriteLine($"Привет, студент {student.Name}");
            Console.WriteLine("1. Показать мои оценки.");
            Console.WriteLine("2. Записаться на новый курс.");
            Console.WriteLine("0. Выйти из аккаунта.");

            int? choice = ConsoleInput.ReadMenuChoice(2);
            if (choice == null || choice == 0)
            {
                return;
            }

            if (choice == 1)
            {
                ShowGrades(student);
            }
            if(choice == 2)
            {

            }
        }

        public void ShowGrades(Student student)
        {
            Console.Clear();
            Console.WriteLine("---МОИ ОЦЕНКИ---");

            if (student.Groups.Count == 0)
            {
                Console.WriteLine("Вы пока не зачислены ни в одну группу.");
                Console.WriteLine("Нажмите любую клавишу для возврата.");
                Console.ReadKey();
                return;
            }

            foreach (var group in student.Groups)
            {
                var grades = _school.GetGrades(student, group);
                string gradeText = "оценок нет";
                string averageText = "";

                if (grades.Count > 0)
                {
                    gradeText = string.Join(", ", grades);
                    averageText = $" | Средний балл: {grades.Average():F1}";
                }
                Console.WriteLine($"Группа #{group.Id} | Предмет {group.Course.Name} | Оценки: {gradeText}{averageText}");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата");
            Console.ReadKey();
        }

        private void EnrollToCourse(Student student)
        {
            Console.Clear();
            Console.WriteLine("---ДОСТУПНЫЕ КУРСЫ---");


        }
    }
}