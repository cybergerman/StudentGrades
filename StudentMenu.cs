using System;
using System.Linq;

namespace StudentGrades
{
    /// <summary>
    /// Меню студента: оценки и запись на курсы
    /// </summary>
    internal class StudentMenu
    {
        private readonly School _school;

        /// <summary>
        /// Создает меню студента
        /// </summary>
        /// <param name="school">Школа, с которой работает студент</param>
        public StudentMenu(School school)
        {
            _school = school;
        }

        /// <summary>
        /// Главное меню студента
        /// </summary>
        /// <param name="student">Студент, прошедший логин</param>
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

        /// <summary>
        /// Меню просмотра оценок
        /// </summary>
        /// <param name="student">Студент, прошедший логин</param>
        private void ShowGrades(Student student)
        {
            Console.Clear();
            Console.WriteLine("--- МОИ ОЦЕНКИ ---");

            if (student.Groups.Count == 0)
            {
                Console.WriteLine("Вы пока не зачислены ни в одну группу.");
                MenuHelper.Pause();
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

            MenuHelper.Pause();
        }

        /// <summary>
        /// Меню записи на курс
        /// </summary>
        /// <param name="student">Студент, прошедший логин</param>
        private void EnrollToCourse(Student student)
        {
            Console.Clear();
            Console.WriteLine("--- ДОСТУПНЫЕ КУРСЫ ---");

            var availableGroups = _school.Groups.Values.Where(g => !student.Groups.Contains(g) && g.VacantPlaces > 0).ToList();

            if (availableGroups.Count == 0)
            {
                Console.WriteLine("Нет доступных курсов со свободными местами");
                MenuHelper.Pause();
                return;
            }

            Group selectedGroup = MenuHelper.SelectFromList(availableGroups, g => $"{g.Course.Name} (Группа #{g.Id})\n  Описание: {g.Course.Description}", "Выберите курс для записи");

            if (selectedGroup == null)
            {
                return;
            }

            if (_school.EnrollStudentToGroup(student, selectedGroup))
            {
                DataStorage.Save(_school);
                Console.WriteLine($"Вы успешно зачислены на курс {selectedGroup.Course.Name}");
            }
            else
            {
                Console.WriteLine("Нет свободных мест");
            }

            MenuHelper.Pause();
        }
    }
}
