using System;

namespace StudentGrades
{
    internal class TeacherMenu
    {
        private readonly School _school;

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
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("---МОИ ГРУППЫ");
                // 1. Выводим список
                for (int i = 0; i < teacher.TaughtGroups.Count; i++)
                {
                    Group group = teacher.TaughtGroups[i];
                    Console.WriteLine($"{i + 1}. {group.Course.Name} (Группа #{group.Id})");
                }

                Console.WriteLine("0. Назад");

                // 2. Запрашиваем выбор
                int? choice = ConsoleInput.ReadMenuChoice(teacher.TaughtGroups.Count);

                if (choice == null || choice == 0)
                {
                    return;
                }

                // 3. Получаем группу
                Group selectedGroup = teacher.TaughtGroups[choice.Value - 1];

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
            // 1. Проверка на пустоту
            if (group.EnrolledStudents.Count == 0)
            {
                Console.WriteLine("В этой группе пока нет студентов");
                Console.WriteLine("Нажмите любую клавишу для возврата...");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"---СТУДЕНТЫ ГРУППЫ {group.Course.Name} (Группа # {group.Id})");
                // 2. Вывод списка оценок
                for (int i = 0; i < group.EnrolledStudents.Count; i++)
                {
                    Student student = group.EnrolledStudents[i];
                    var studentGrades = _school.GetGrades(student, group);

                    // Формируем красивую строку оценок
                    string gradesText = studentGrades.Count > 0 ? string.Join(", ", studentGrades) : "оценок нет";
                    Console.WriteLine($"{i + 1}. {student.Name} | Оценки: {gradesText}");
                }
                Console.WriteLine("\n0. Назад");

                // 3. Меню выбора
                int? choice = ConsoleInput.ReadMenuChoice(group.EnrolledStudents.Count);
                if (choice == null || choice == 0)
                {
                    return;// Возврат в список групп
                }

                // 4. Получаем выбранного студента
                Student selectedStudent = group.EnrolledStudents[choice.Value - 1];

                //5. Выставляем оценку студенту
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
            Console.WriteLine("---ВЫСТАВЛЕНИЕ ОЦЕНКИ---");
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
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("\n Ошибка: не удалось выставить оценку. Оценка должна быть от 2 до 5");
                Console.ReadKey();
            }
        }
    }
}
