using System;

class Student
{
    public int age;
    private string name;

    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }
}
class program
{
    static void Main()
    {

        Student s1 = new Student();
        s1.Name = "Aneeza";
        s1.age = 12;
        Console.WriteLine(s1.Name);
        Console.WriteLine(s1.age);
    }
}
