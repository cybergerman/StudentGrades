namespace StudentGrades
{
    /// <summary>
    /// Роли пользователей системы.
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Студент. Записывается на курсы,
        /// просматривает полученные оценки.
        /// </summary>
        Student,

        /// <summary>
        /// Преподаватель. Выставляет оценки.
        /// </summary>
        Teacher,

        /// <summary>
        /// Пользователь. Базовый класс.
        /// Используется до регистрации
        /// и получения пользователем роли.
        /// </summary>
        User
    }
}