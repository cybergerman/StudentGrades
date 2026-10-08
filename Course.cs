namespace StudentGrades
{
    public class Course
    {




        //название курса

        public string Name { get; set; }

        public string Description { get; set; }

        //конструктор по умолчанию
        public Course() { }

        //Ещё конструктор
        public Course(string name, string description)
        {
            {
                Name = name;
                Description = description;
            }

        }
    }
}
