using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Student;

namespace Ктшка3
{
    internal class Program
    {   
        static void Main(string[] args)
        {
            Console.WriteLine("демонстрация модификаторов доступа");
            // создание объектов Student
            Student student1 = new Student("Петр Петров", 1001, 3.2);
            Student student2 = new Student("Катерина Кисова", 1002, 3.9);
            student1.DisplayInfo();
            student1.Name = "Иван Смайл"; // изменение public свойства
            student1.SetGPA(3.8);
            student2.SetGPA(5.0); // будет сообщение об ошибке

            Console.WriteLine("\nтестирование AdvancedStudent");

            // создание продвинутого студента
            AdvancedStudent advancedStudent = new AdvancedStudent("Вася Тренер", 2001, 4.0);
            advancedStudent.DisplayInfo();
            advancedStudent.AddResearchTopic("Физика");
            advancedStudent.DisplayGPA();
            advancedStudent.ShowAcademicStatus();

            Console.WriteLine("\nтестирование StudentManager");
            StudentManager manager = new StudentManager();
            manager.ProcessStudent(student1);
            manager.CheckAcademicStatus(advancedStudent);

            Console.WriteLine("\nдемонстрация ограничений доступа");
            Console.WriteLine("\nпрограмма завершена успешно!");
            Console.ReadLine();
        }
    }
}

public class Student
{ //доступно всем из любого места
    public string Name { get; set; } // основная информация о студенте
                                     //доступно только в пределах этой сборки
    internal int StudentId { get; set; } // айди нужен только внутри системы
                                         
    protected double GPA //средний балл - GPA. с защитой от неправильных значений
    {
        get { return _gpa; }
        set
        {
            
            if (value >= 0.0 && value <= 4.0)
            {  //валидация
                _gpa = value;
            }
            else
            {
                Console.WriteLine("ошибка: средний балл должен быть от 0.0 до 4.0");
            }
        }
    }
    private double _gpa;
    //нужен для внутреннего использования
    private string _personalCode; // секретный код
    public Student(string name, int studentId, double initialGPA = 0.0)
    {
        Name = name;
        StudentId = studentId;
        GPA = initialGPA; // свойство с валидацией
        _personalCode = GeneratePersonalCode(); // вызываем protected метод
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"студент: {Name}, ID: {StudentId}");
        Console.WriteLine($"средний балл: {GPA}");
        Console.WriteLine($"персональный код: {_personalCode}"); // показываем код
    }
    internal void SetGPA(double newGPA) //internal для функционала библиотеки
    {
        GPA = newGPA; // свойство с валидацией
        Console.WriteLine($"GPA установлено: {GPA}");
    }
    protected virtual string GeneratePersonalCode() // наследственный функционал
    {
       
        return $"STD_{StudentId}";
    }
    protected internal string GetAcademicStatus()
    {
       
        if (GPA >= 4.5)
        {
            return "отличник555";
        }
        else
        {
            return "хорошист444";
        }
    }
    private void ValidateData()
    {
        
        if (string.IsNullOrEmpty(Name))
        {
            Console.WriteLine("имя не может быть пустым");
        }
    }
    
    public class AdvancedStudent : Student
    {
        private string[] _researchTopics; // private внутреннний массив анализа
        public AdvancedStudent(string name, int studentId, double initialGPA = 0.0)
            : base(name, studentId, initialGPA)
        {
            _researchTopics = new string[0]; // создаем пустой массив
        }
        protected override string GeneratePersonalCode()
        {
            // генерируем код
            return $"ADV_{StudentId}";
        }
        public void AddResearchTopic(string topic)
        {
            // добавляем тему исследования в массив
            Array.Resize(ref _researchTopics, _researchTopics.Length + 1);
            _researchTopics[_researchTopics.Length - 1] = topic;
            Console.WriteLine($"добавлена тема исследования: {topic}");
        }
        public void DisplayGPA()
        {
            Console.WriteLine($"средний балл продвинутого студента: {GPA}");
        }
        public void ShowAcademicStatus()
        {
            string status = GetAcademicStatus();
            Console.WriteLine($"статус студента: {status}");
        }
    }
    internal class StudentManager
    {
        internal void ProcessStudent(Student student)
        {
            Console.WriteLine($"обработка студента: {student.Name}");
            student.SetGPA(3.7);
            student.DisplayInfo();
        }
        internal void CheckAcademicStatus(Student student)
        {
            string status = student.GetAcademicStatus();
            Console.WriteLine($"статус успеваемости: {status}");
        }
    }
}