namespace StudentGrades
{
    /// <summary>
    /// Предметы, дисциплины, которые доступны в школе.
    /// </summary>
    public class Course
    {
        /// <summary>
        /// Название курса(предмета).
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Описание курса(предмета).
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Пользовательский конструктор Course
        /// </summary>
        /// <param name="name">Название курса</param>
        /// <param name="description">Описание курса</param>
        public Course(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
