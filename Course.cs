namespace StudentGrades
{
    public class Course
    {
        //название курса
        public string Name { get; private set; }
        public string Description { get; private set; }

        public Course(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
