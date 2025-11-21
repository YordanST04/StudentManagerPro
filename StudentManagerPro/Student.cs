using System;

// Клас: Student
// Автор: Йордан Стефанов (Ф113288)
// Описание: Представлява един студент с име, факултетен номер и оценка

namespace StudentManagerPro
{
    public class Student
    {
        // Свойства
        public string Name { get; set; }   // Име на студента
        public string FN { get; set; }     // Факултетен номер
        public string Grade { get; set; }  // Оценка

        // Конструктор
        public Student(string name, string fn, string grade)
        {
            Name = name;
            FN = fn;
            Grade = grade;
        }

        // Начин, по който студентът ще се показва в ListBox
        public override string ToString()
        {
            return $"{Name} - {FN} - Оценка: {Grade}";
        }
    }
}
