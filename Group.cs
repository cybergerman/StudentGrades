using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentGrades_BACKUP;

namespace StudentGrades_BACKUP
{
    public class Group
    {

        public Group() { }

        public Group(Course course, Teacher teacher, int totalPlaces)
        {
            Course = course;
            Teacher = teacher;
            TotalPlaces = totalPlaces;
        }

        public int Id { get; set; }

        //Пароль для преподавателя
        /*Стоит ли пароли для преподавателей хранить отдельно?*/
        public string GroupРassword { get; set; }

        /*"всего мест", из
        неё в свойстве ниже вычитаем количество 
        студентов на курсе = кол-во свободных мест.*/


        public int TotalPlaces { get; set; } = 5;


        public int VacantPlaces => TotalPlaces - EnrolledStudents.Count;
        /*Подробная запись
         public int VacantPlaces
            {
                get { return TotalPlaces - EnrolledStudents.Count; }
            }
         */
        //VacantPlaces - EnrolledStudents.Length = сколько свободных мест,
        //тогда логичнее переименовать в "TotalPlaces


        //Список зачисленных студентов
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();


        /*как нам быть если мы хотим записаться к конкретному преподавателю?
         * нужно ли в классе Course поле teacherName? 
         * эту информацию будет хранить каждый экземпляр класса?
         * Студент хочет попасть к конкретному преподавателю по математике
         * как ему это сделать?
         * */
        public Teacher Teacher { get; set; }
        //TODO Добавить словарь оценок
        //UPD словарь оценок будет логичнее в GradeList. Наверное наследует оттуда?

        public Course Course { get; set; }
    }
}
