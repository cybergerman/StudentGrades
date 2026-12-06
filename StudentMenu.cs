using System;
using System.Collections.Generic;
using System.Linq;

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
            while (true)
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
                if (choice == 2)
                {
                    EnrollToCourse(student);
                }
            }
        }

        private void ShowGrades(Student student)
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

            List<Group> availableGroups = new List<Group>();
            // Посмотреть список всех групп (кроме тех, в которых студент уже учится)
            foreach (var group in _school.Groups.Values)
            {
                if (!student.Groups.Contains(group) && group.VacantPlaces > 0)
                {
                    availableGroups.Add(group);
                }
            }

            if (availableGroups.Count == 0)
            {
                Console.WriteLine("Нет доступных курсов со свободными местами");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < availableGroups.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableGroups[i].Course.Name} (Группа #{availableGroups[i].Id})");
                Console.WriteLine($"   Описание: {availableGroups[i].Course.Description}");
            }

            int? choice = ConsoleInput.ReadMenuChoice(availableGroups.Count, 1, "Выберите курс для записи.");

            if (choice == null || choice == 0)
            {
                return;
            }

            var selectedGroup = availableGroups[choice.Value - 1];
            if (_school.EnrollStudentToGroup(student, selectedGroup))
            {
                DataStorage.Save(_school);
                Console.WriteLine($"Вы успешно зачислены на курс {selectedGroup.Course.Name}");
            }
            else
            {
                Console.WriteLine("Нет свободных мест");
            }

            Console.WriteLine("Нажмите любую клавишу для возврата...");
            Console.ReadKey();
            return;
        }
    }
}
