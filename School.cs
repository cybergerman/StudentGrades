using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace StudentGrades
{
    /// <summary>
    /// Центральный узел. Отвечает за бизнес логику.
    /// Связывает остальные классы между собой.
    /// Регистрация и аутентификация пользователей. 
    /// Добавление новых курсов и групп.
    /// </summary>
    public class School
    {
        private List<Admin> _admins = new List<Admin>();
        private List<Student> _students = new List<Student>();
        //email -> User. Пароли зарегистрированных пользователей хранятся здесь
        private Dictionary<string, User> _usersByEmail = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
        private List<Teacher> _teachers = new List<Teacher>();
        private Dictionary<int, Group> _groups = new Dictionary<int, Group>();
        private GradeList _gradeList = new GradeList();
        private Dictionary<string, Course> _courses = new Dictionary<string, Course>(StringComparer.OrdinalIgnoreCase);
        private List<string> _specializations = new List<string>();

        private readonly ReadOnlyCollection<Admin> _adminsReadOnly;
        private readonly ReadOnlyCollection<Student> _studentsReadOnly;
        private readonly ReadOnlyDictionary<string, Course> _coursesReadOnly;
        private readonly ReadOnlyDictionary<int, Group> _groupsReadOnly;
        private readonly ReadOnlyCollection<Teacher> _teachersReadOnly;
        private readonly ReadOnlyCollection<string> _specializationsReadOnly;

        /// <summary>
        /// Инициализирует новый экземпляр школы.
        /// Создает внутренние коллекции и настраивает доступ к ним только для чтения.
        /// </summary>
        public School()
        {
            _adminsReadOnly = _admins.AsReadOnly();
            _studentsReadOnly = _students.AsReadOnly();
            _coursesReadOnly = new ReadOnlyDictionary<string, Course>(_courses);
            _groupsReadOnly = new ReadOnlyDictionary<int, Group>(_groups);
            _teachersReadOnly = _teachers.AsReadOnly();
            _specializationsReadOnly = _specializations.AsReadOnly();
        }

        /// <summary>
        /// Список всех администраторов (только для чтения).
        /// </summary>
        public IReadOnlyList<Admin> Admins => _adminsReadOnly;

        /// <summary>
        /// Список студентов (только для чтения).
        /// </summary>
        public IReadOnlyList<Student> Students => _studentsReadOnly;

        /// <summary>
        /// Словарь всех курсов школы (только для чтения).
        /// </summary>
        public IReadOnlyDictionary<string, Course> Courses => _coursesReadOnly;

        /// <summary>
        /// Словарь всех групп школы (только для чтения).
        /// </summary>
        public IReadOnlyDictionary<int, Group> Groups => _groupsReadOnly;

        /// <summary>
        /// Список всех преподавателей школы ( только для чтения).
        /// </summary>
        public IReadOnlyList<Teacher> Teachers => _teachersReadOnly;

        /// <summary>
        /// Список специализаций школы
        /// </summary>
        public IReadOnlyList<string> Specializations => _specializationsReadOnly;

        /// <summary>
        /// Валидация пользовательских данных.
        /// Создание объекта Student или Teacher в зависимости от роли.
        /// Добавление пользователя в словарь email - пользователь.
        /// </summary>        
        /// <returns>Новый пользователь</returns>
        private User RegisterUser(string name, string email, string password, UserRole role, List<string> specializations = null)
        {
            name = name?.Trim();
            email = email?.Trim();
            User newUser = null;
            //1. Валидация 
            EnsureUserCanBeRegistered(name, email, password);

            //2. Создаём объект в зависимости от роли
            if (role == UserRole.Student)
            {
                var student = new Student(name, email, password);
                _students.Add(student);
                newUser = student;
            }
            else if (role == UserRole.Teacher)
            {
                var teacher = new Teacher(name, email, password, specializations ?? new List<string>());
                _teachers.Add(teacher);
                newUser = teacher;
            }
            else if (role == UserRole.Admin)
            {
                var admin = new Admin(name, email, password);
                _admins.Add(admin);
                newUser = admin;
            }
            else
            {
                return null;
            }

            //3. Сохранение в общий словарь
            _usersByEmail[email] = newUser;

            return newUser;
        }

        /// <summary>
        /// Регистрация администратора (Учебной части).
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если данные не прошли валидацию.</exception>
        /// <returns></returns>
        internal Admin RegisterAdmin(string name, string email, string password)
        {
            return RegisterUser(name, email, password, UserRole.Admin) as Admin;
        }

        /// <summary>
        /// Регистрация студента. Создание Student.
        /// </summary>
        /// <returns>Вызов метода RegisterUser с созданием экземпляра Student</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если имя, email или пароль не прошли валидацию, либо email уже занят.</exception>
        public Student RegisterStudent(string name, string email, string password)
        {
            return RegisterUser(name, email, password, UserRole.Student) as Student;
        }

        /// <summary>
        /// Проверки и зачисление студента
        /// в группу в случае успеха.
        /// Установление связи студент - группа, группа - студент.
        /// </summary>
        /// <param name="student">Студент</param>
        /// <param name="group">Группа для зачисления</param>
        /// <returns>Результат зачисления студента в группу.</returns>
        public bool EnrollStudentToGroup(Student student, Group group)
        {
            if (student == null || group == null || !_groups.ContainsKey(group.Id))
            {
                return false;
            }
            if (group.VacantPlaces < 1)
            {
                return false;
            }
            if (student.Groups.Contains(group))
            {
                return false;
            }
            if (!_students.Contains(student))
            {
                return false;
            }
            student.AddGroup(group);
            group.AddStudent(student);
            return true;
        }

        /// <summary>
        /// Регистрация преподавателя.
        /// Использование пользовательских данных в качестве аргументов.
        /// </summary>
        /// <returns>Вызов метода регистрации пользователя как преподавателя.</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если имя, email или пароль не прошли валидацию, либо email уже занят.</exception>
        public Teacher RegisterTeacher(string name, string email, string password, List<string> specializations)
        {
            return RegisterUser(name, email, password, UserRole.Teacher, specializations) as Teacher;
        }

        /// <summary>
        /// Создание новой группы.
        /// Добавление в список групп школы.
        /// Связывание группы с её преподавателем.
        /// </summary>
        /// <param name="course">Предмет</param>
        /// <param name="teacher">Преподаватель</param>
        /// <param name="totalPlaces">Количество мест в группе</param>
        /// <returns>Новая группа</returns>
        public Group CreateGroup(Course course, Teacher teacher, int totalPlaces)
        {
            if (course == null || !_courses.ContainsValue(course))
            {
                throw new ArgumentException("Курс не зарегистрирован в школе", nameof(course));
            }
            if (teacher == null || !_teachers.Contains(teacher))
            {
                throw new ArgumentException("Преподаватель не зарегистрирован в школе", nameof(teacher));
            }
            //Создаем группу в конструкторе
            var group = new Group(course, teacher, totalPlaces);
            //Добавляем в список групп
            _groups.Add(group.Id, group);
            //Связываем группу с учителем
            group.Teacher.AddTaughtGroup(group);
            return group;
        }

        /// <summary>
        /// Создать и добавить новый курс в школу.
        /// </summary>
        /// <param name="name">Имя курса. Не может быть пустым.</param>
        /// <param name="description">Описание курса. Может быть пустым.</param>
        /// <returns>Новый экземпляр класса Course.</returns>
        /// <exception cref="ArgumentException">Название курса пустое, или курс с таким названием существует.</exception>
        public Course CreateCourse(string name, string description)
        {
            name = name?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Название курса не может быть пустым");
            }
            if (_courses.ContainsKey(name))
            {
                throw new ArgumentException("Курс с таким названием уже существует");
            }
            var course = new Course(name, description);
            _courses.Add(course.Name, course);
            return course;
        }

        /// <summary>
        /// Общая валидация ввода перед регистрацией пользователя
        /// </summary>
        /// <param name="name">Имя пользователя (от 6 до 25 символов)</param>
        /// <param name="email">Email пользователя в формате example@mail.ru</param>
        /// <param name="password">Пароль пользователя (от 8 до 20 символов)</param>
        private void EnsureUserCanBeRegistered(string name, string email, string password)
        {
            if (!InputValidator.IsValidEmail(email))
            {
                throw new ArgumentException("Ошибка. Введите email в формате: example@mail.ru", nameof(email));
            }
            if (_usersByEmail.ContainsKey(email))
            {
                throw new ArgumentException("Ошибка. Этот email уже зарегистрирован", nameof(email));
            }
            if (!InputValidator.IsValidName(name))
            {
                throw new ArgumentException("Ошибка. Введите имя в формате: Иван Иванов", nameof(name));
            }
            if (!InputValidator.IsValidPassword(password))
            {
                throw new ArgumentException("Ошибка. Пароль должен быть от 8 до 20 символов. Запрещены символы: $ ? % ^ & * @ # ", nameof(password));
            }
        }

        /// <summary>
        /// Проверяет email и password пользователя
        /// </summary>
        /// <param name="email">email пользователя. Не может быть пустым.</param>
        /// <param name="password">Пароль ранее зарегистрированный в системе.</param>
        /// <returns>Авторизованный пользователь или null</returns>
        public User Authenticate(string email, string password)
        {
            if (string.IsNullOrEmpty(email))
            {
                return null;
            }

            email = email.Trim();

            if (_usersByEmail.TryGetValue(email, out User user))
            {
                if (user.Password == password)
                {
                    return user;
                }
            }
            return null;
        }

        /// <summary>
        /// Проверки и добавление студенту
        /// оценки по предмету в случае успеха.
        /// </summary>
        /// <param name="student">Студент. Должен быть в списке EnrolledStudents. Не может быть пустым.</param>
        /// <param name="group">Группа(предмет). Должна быть в словаре _groups. Не может быть пустым</param>
        /// <param name="teacher">Преподаватель группы.</param>
        /// <param name="grade">Оценка. Число от 2 до 5 включительно.</param>        
        /// <returns>Результат добавления оценки студенту</returns>
        public bool AddGrade(Student student, Group group, Teacher teacher, int grade)
        {
            if (student == null || group == null || grade < 2 || grade > 5)
            {
                return false;
            }
            if (!group.EnrolledStudents.Contains(student) || !_groups.ContainsKey(group.Id))
            {
                return false;
            }
            if (!_students.Contains(student))
            {
                return false;
            }
            if (group.Teacher != teacher)
            {
                return false;
            }
            _gradeList.AddGrade(student, group, grade);
            return true;
        }

        /// <summary>
        /// Получение списка оценок студента в группе
        /// </summary>
        /// <param name="student">Студент. Должен быть в списке EnrolledStudents. Не может быть пустым</param>
        /// <param name="group">Группа</param>
        /// <returns>Список оценок студента в группе. </returns>
        public List<int> GetGrades(Student student, Group group)
        {
            if (student == null || group == null)
            {
                return new List<int>();
            }
            if (!group.EnrolledStudents.Contains(student))
            {
                return new List<int>();
            }
            return _gradeList.GetGrades(student, group);
        }

        /// <summary>
        /// Вычисляет средний балл группы.
        /// </summary>
        /// <param name="group">Группа, для которой считается средний балл</param>
        /// <returns>Средний балл группы(сумма/кол-во оценок); 0, если оценок нет.</returns>
        public double GetGroupAverage(Group group)
        {
            if (group == null)
            {
                return 0;
            }

            int totalSum = 0;
            int totalCount = 0;

            foreach (Student student in group.EnrolledStudents)
            {
                var grades = GetGrades(student, group);

                foreach (var grade in grades)
                {
                    totalSum += grade;
                    totalCount++;
                }
            }

            if (totalCount == 0)
            {
                return 0;
            }
            return (double)totalSum / totalCount;
        }

        /// <summary>
        /// Загрузка зарегистрированного администратора
        /// </summary>
        /// <param name="name">Имя зарегистрированного администратора</param>
        /// <param name="email">Почта зарегистрированного администратора</param>
        /// <param name="password">Пароль зарегистрированного администратора</param>
        /// <param name="id">id зарегистрированного администратора</param>
        /// <returns></returns>
        internal Admin LoadAdmin(string name, string email, string password, int id)
        {
            var admin = new Admin(name, email, password, id);
            _admins.Add(admin);
            _usersByEmail[email] = admin;
            return admin;
        }

        /// <summary>
        /// Загрузка зарегистрированного студента
        /// </summary>
        /// <param name="name">Имя зарегистрированного студента</param>
        /// <param name="email">Почта зарегистрированного студента</param>
        /// <param name="password">Пароль зарегистрированного студента</param>
        /// <param name="id">id зарегистрированного студента</param>
        /// <returns>Зарегистрированный студент</returns>
        internal Student LoadStudent(string name, string email, string password, int id)
        {
            var student = new Student(name, email, password, id);
            _students.Add(student);
            _usersByEmail[email] = student;
            return student;
        }

        /// <summary>
        /// Загрузка зарегистрированного преподавателя
        /// </summary>
        /// <param name="name">Имя зарегистрированного преподавателя</param>
        /// <param name="email">Почта зарегистрированного преподавателя</param>
        /// <param name="password">Пароль зарегистрированного преподавателя</param>
        /// <param name="id">id зарегистрированного преподавателя</param>
        /// <returns>Зарегистрированный преподаватель</returns>
        internal Teacher LoadTeacher(string name, string email, string password, List<string> specializations, int id)
        {
            var teacher = new Teacher(name, email, password, specializations, id);
            _teachers.Add(teacher);
            _usersByEmail[email] = teacher;
            return teacher;
        }

        /// <summary>
        /// Загрузка зарегистрированной группы
        /// </summary>
        /// <param name="course">Предмет зарегистрированной группы</param>
        /// <param name="teacher">Преподаватель зарегистрированной группы</param>
        /// <param name="totalPlaces">Всего мест</param>
        /// <param name="id">id зарегистрированной группы</param>
        /// <returns>Зарегистрированная группа</returns>
        internal Group LoadGroup(Course course, Teacher teacher, int totalPlaces, int id)
        {
            var group = new Group(course, teacher, totalPlaces, id);
            _groups.Add(group.Id, group);
            teacher.AddTaughtGroup(group);
            return group;
        }

        /// <summary>
        /// Добавить новую специализацию в школу
        /// </summary>
        /// <param name="spec">Специализация для добавления</param>
        /// <exception cref="ArgumentException">Специализация не может быть пустой. Проверка на дублирование</exception>
        public void AddSpecialization(string spec)
        {
            spec = spec?.Trim();
            if (string.IsNullOrWhiteSpace(spec))
            {
                throw new ArgumentException("Специализация не может быть пустой");
            }
            if (_specializations.Contains(spec, StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Такая специализация уже существует");
            }

            _specializations.Add(spec);
        }
    }
}


