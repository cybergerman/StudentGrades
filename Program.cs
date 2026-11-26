using System;

namespace StudentGrades
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //1. Пытаемся загрузить данные
            var school = DataStorage.Load();

            //2. Если данных нет (первый запуск)
            if (school == null)
            {
                school = new School();
                DataSeeder.Seed(school);
                Console.WriteLine("Создана новая школа.");
            }
            else
            {
                Console.WriteLine("Данные успешно загружены из файла!");
            }

            //3. Запускаем приложение
            var app = new Application(school);
            app.Run();

            // 4. Сохраняем данные при выходе
            Console.WriteLine("Сохранение данных в файл");
            DataStorage.Save(school);
            Console.WriteLine("Данные успешно сохранены!");
            Console.ReadKey();

        }
    }
}
