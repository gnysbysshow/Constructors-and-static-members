using System;


namespace Constructors_and_static_members
{
    internal class Task2
    {
        static void Main0()
        {
            Student student1 = new Student(); 
            Student student2 = new Student("Анна");   
            Student student3 = new Student("Максим", 20); 
            Student student4 = new Student("Екатерина", 19, "CИС-224", 4.8);     

            Console.WriteLine("Список студентов:");
            student1.PrintInfo();
            student2.PrintInfo();
            student3.PrintInfo();
            student4.PrintInfo();

            Console.WriteLine($"\nОбщее количество студентов: {Student.GetTotalStudents()}");
        }
    }
}

public class Student
{
    public string Name;
    public int Age;
    public string Group;
    public double AverageGrade;

    private static int totalStudents = 0;

    public Student()
    {
        Name = "Неизвестно";
        Age = 18;
        Group = "Не определена";
        AverageGrade = 0;
        totalStudents++;
    }

    public Student(string name) : this() 
    {
        Name = name;
    }

    public Student(string name, int age) : this(name)
    {
        Age = age;
    }


    public Student(string name, int age, string group, double averageGrade)
    {
        Name = name;
        Age = age;
        Group = group;
        AverageGrade = averageGrade;
        totalStudents++;
    }


    public static int GetTotalStudents()
    {
        return totalStudents;
    }


    public void PrintInfo()
    {
        Console.WriteLine($"Студент: {Name}, Возраст: {Age}, Группа: {Group}, Средний балл: {AverageGrade:F2}");
    }
}
