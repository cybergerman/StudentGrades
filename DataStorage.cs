using System.IO;
using System.Text.Json;
using System.Linq;
using System;

namespace StudentGrades
{
    /// <summary>
    /// Хранение данных
    /// </summary>
    internal static class DataStorage
    {
        private const string FilePath = "school_data.json";

        /// <summary>
        /// Сохранение экземпляра школы в файл(Студенты, преподаватели, 
        /// </summary>
        /// <param name="school">Экземпляр школы, использованный в сессии</param>
        public static void Save(School school)
        {
            var dto = new SchoolDto();
            dto.AvailableSpecializations = school.Specializations.ToList();

            foreach (var admin in school.Admins)
            {
                dto.Admins.Add(new AdminDto
                {
                    Id = admin.Id,
                    Name = admin.Name,
                    Email = admin.Email,
                    Password = admin.Password,
                });
            }

            foreach (var student in school.Students)
            {
                dto.Students.Add(new StudentDto
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Password = student.Password,
                });
            }

            foreach (var teacher in school.Teachers)
            {
                dto.Teachers.Add(new TeacherDto
                {
                    Id = teacher.Id,
                    Name = teacher.Name,
                    Specializations = teacher.Specializations,
                    Email = teacher.Email,
                    Password = teacher.Password,
                });
            }

            foreach (var course in school.Courses.Values)
            {
                dto.Courses.Add(new CourseDto
                {
                    Name = course.Name,
                    Description = course.Description,
                });
            }

            foreach (var group in school.Groups.Values)
            {
                dto.Groups.Add(new GroupDto
                {
                    Id = group.Id,
                    CourseName = group.Course.Name,
                    TeacherId = group.Teacher.Id,
                    TotalPlaces = group.TotalPlaces,
                    EnrolledStudentIds = group.EnrolledStudents.Select(s => s.Id).ToList()
                });
            }

            //Сохранение оценок
            foreach (var student in school.Students)
            {
                foreach (var group in student.Groups)
                {
                    var grades = school.GetGrades(student, group);
                    if (grades.Count > 0)
                    {
                        dto.Grades.Add(new GradeEntryDto
                        {
                            StudentId = student.Id,
                            GroupId = group.Id,
                            Grades = grades
                        });
                    }
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(dto, options);
            File.WriteAllText(FilePath, json);
        }

        /// <summary>
        /// Загрузка экземпляра школы
        /// </summary>
        /// <returns>Экземпляр школы с сохраненными данными или null</returns>
        public static School Load()
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }

            string json = File.ReadAllText(FilePath);
            SchoolDto dto;

            try
            {
                dto = JsonSerializer.Deserialize<SchoolDto>(json);
            }
            catch (JsonException)
            {
                string backupPath = FilePath + ".corrupted";
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                }
                File.Move(FilePath, backupPath);
                Console.WriteLine("Ошибка: файл сохранения поврежден. Создаем новую школу.");
                return null;
            }

            if (dto == null)
            {
                return null;
            }

            var school = new School();

            // Восстанавливаем администраторов
            foreach (var adminDto in dto.Admins)
            {
                school.LoadAdmin(adminDto.Name, adminDto.Email, adminDto.Password, adminDto.Id);
            }
            if (school.Admins.Count == 0)
            {
                // Миграция
                school.RegisterAdmin("Главный админ (восстановлен)", "admin@mail.ru", "admin123");
            }

            // Восстанавливаем специализации
            if (dto.AvailableSpecializations != null && dto.AvailableSpecializations.Count > 0)
            {
                foreach (var spec in dto.AvailableSpecializations)
                {
                    school.AddSpecialization(spec);
                }
            }
            else
            {
               foreach(var spec in Defaults.Specializations)
                {
                    school.AddSpecialization(spec);
                }
            }
            // Восстанавливаем курсы
            foreach (var courseDto in dto.Courses)
            {
                school.CreateCourse(courseDto.Name, courseDto.Description);
            }

            // Восстанавливаем учителей
            foreach (var teacherDto in dto.Teachers)
            {
                school.LoadTeacher(teacherDto.Name, teacherDto.Email, teacherDto.Password, teacherDto.Specializations, teacherDto.Id);
            }

            // Восстанавливаем студентов
            foreach (var studentDto in dto.Students)
            {
                school.LoadStudent(studentDto.Name, studentDto.Email, studentDto.Password, studentDto.Id);
            }

            // Восстанавливаем группы и связи
            foreach (var groupDto in dto.Groups)
            {
                // Ищем курс и учителя по их именам/id
                if (school.Courses.TryGetValue(groupDto.CourseName, out var course))
                {
                    var teacher = school.Teachers.FirstOrDefault(t => t.Id == groupDto.TeacherId);

                    if (teacher != null)
                    {
                        var group = school.LoadGroup(course, teacher, groupDto.TotalPlaces, groupDto.Id);

                        // Зачисляем студентов в эту группу.
                        foreach (var studentId in groupDto.EnrolledStudentIds)
                        {
                            var student = school.Students.FirstOrDefault(s => s.Id == studentId);

                            if (student != null)
                            {
                                school.EnrollStudentToGroup(student, group);
                            }
                        }
                    }
                }
            }

            // Восстанавливаем оценки
            foreach (var gradeDto in dto.Grades)
            {
                var student = school.Students.FirstOrDefault(s => s.Id == gradeDto.StudentId);
                var group = school.Groups.Values.FirstOrDefault(g => g.Id == gradeDto.GroupId);

                if (student != null && group != null)
                {
                    //Нужен преподаватель группы, потому что AddGrade проверяет принадлежность преподавателя к группе
                    var teacher = group.Teacher;

                    //
                    foreach (var grade in gradeDto.Grades)
                    {
                        school.AddGrade(student, group, teacher, grade);
                    }
                }
            }

            // Миграция специализаций преподавателей
            foreach (var teacher in school.Teachers)
            {
                if (teacher.Specializations.Count == 0 && teacher.TaughtGroups.Count > 0)
                {
                    foreach (var group in teacher.TaughtGroups)
                    {
                        teacher.AddSpecialization(group.Course.Name);
                    }
                }
            }
            return school;
        }


    }
}