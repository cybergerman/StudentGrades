using System;
using System.Linq;

namespace StudentGrades
{
    /// <summary>
    /// Меню преподавателя
    /// </summary>
    internal class TeacherMenu
    {
        private readonly School _school;

        /// <summary>
        /// Создает меню преподавателя
        /// </summary>
        /// <param name="school">Школа, с которой работает преподаватель.</param>
        public TeacherMenu(School school)
        {
            _school = school;
        }

        /// <summary>
        /// Главное меню преподавателя
        /// </summary>
        /// <param name="teacher">Преподаватель прошедший логин.</param>
        public void Show(Teacher teacher)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Привет, преподаватель {teacher.Name}");
                Console.WriteLine("1. Мои группы (управление оценками).");
                Console.WriteLine("0. Выйти из аккаунта. ");

                int? choice = ConsoleInput.ReadMenuChoice(1);

                if (choice == null || choice == 0)
                {
                    return;
                }
                if (choice == 1)
                {
                    ShowTaughtGroups(teacher);
                }
            }
        }


        /// <summary>
        /// Показать преподавателю его группы
        /// </summary>
        /// <param name="teacher">Преподаватель, прошедший Login</param>
        private void ShowTaughtGroups(Teacher teacher)
        {
            if (teacher.TaughtGroups.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("У вас ещё нет своих групп");
                MenuHelper.Pause();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- МОИ ГРУППЫ ---");
                //  Выводим список
                Group selectedGroup = MenuHelper.SelectFromList(teacher.TaughtGroups, g => $"{g.Course.Name} (Группа #{g.Id})", "Выберите группу");
                if (selectedGroup == null)
                {
                    return;
                }

                ShowGroupStudents(teacher, selectedGroup);
            }
        }

        /// <summary>
        /// Отобразить студентов группы
        /// </summary>
        /// <param name="teacher">Преподаватель группы.</param>
        /// <param name="group">Группа преподавателя</param>
        private void ShowGroupStudents(Teacher teacher, Group group)
        {
            // Проверка на пустоту
            if (group.EnrolledStudents.Count == 0)
            {
                Console.Clear();
                Console.WriteLine("В этой группе пока нет студентов");
                MenuHelper.Pause();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"--- СТУДЕНТЫ ГРУППЫ {group.Course.Name} (Группа #{group.Id}) ---");
                double avgGroupGrade = _school.GetGroupAverage(group);
                if (avgGroupGrade > 0)
                {
                    Console.WriteLine($"Средний балл группы: {avgGroupGrade:F2}");
                }
                // Вывод списка оценок
                Student selectedStudent = MenuHelper.SelectFromList(
                    group.EnrolledStudents,
                    s =>
                {
                    var grades = _school.GetGrades(s, group);
                    string gradesText = grades.Count > 0 ? string.Join(", ", grades) : "оценок нет";

                    if (grades.Count > 0)
                    {
                        string averageText = $" | Средний балл: {grades.Average():F1}";
                        return $"{s.Name} | Оценки: {gradesText}{averageText}";
                    }
                    else
                    {
                        return $"{s.Name} | Оценки: {gradesText}";
                    }
                }, "Выберите студента");

                if (selectedStudent == null)
                {
                    return;
                }

                // Выставляем оценку студенту
                GradeStudent(group, selectedStudent, teacher);
            }
        }

        /// <summary>
        /// Выставить оценку студенту
        /// </summary>
        /// <param name="group">Группа преподавателя</param>
        /// <param name="student">Студент группы</param>
        /// <param name="teacher">Преподаватель группы.</param>
        private void GradeStudent(Group group, Student student, Teacher teacher)
        {
            Console.Clear();
            Console.WriteLine("--- ВЫСТАВЛЕНИЕ ОЦЕНКИ ---");
            Console.WriteLine($"Студент: {student.Name}");
            Console.WriteLine($"Предмет: {group.Course.Name} (Группа #{group.Id})");

            int? grade = ConsoleInput.ReadMenuChoice(5, 2, "Введите оценку");

            if (grade == null || grade == 0)
            {
                return;
            }

            bool isSuccess = _school.AddGrade(student, group, teacher, grade.Value);

            if (isSuccess)
            {
                DataStorage.Save(_school);
                Console.WriteLine("\n Оценка успешно выставлена");
                MenuHelper.Pause();
            }
            else
            {
                Console.WriteLine("\n Ошибка: не удалось выставить оценку. Оценка должна быть от 2 до 5");
                MenuHelper.Pause();
            }
        }
    }
}
