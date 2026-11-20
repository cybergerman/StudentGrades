using System;

namespace StudentGrades
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Создаем Школу
            var school = new School();
            //2. Заполняем тестовыми данными
            DataSeeder.Seed(school);
            //3. Передаем и запускаем
            var app = new Application(school);
            app.Run();
        }        
    }
}
