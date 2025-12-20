// // 


// using System;

// class Program
// {
//     static void Main()
//     {
//         Console.Write("Enter age: ");
//         string? input = Console.ReadLine();

//         if(int.TryParse(input, out int age))
//         {
//             bool isAdult = age >= 18;
//             Console.WriteLine("Adult? " + isAdult);

//         }
//         else
//         {
//             Console.WriteLine("Invalid age. Please enter a whole number.");
//         }
//     }
// }

internal class Employee:
{
    string Skill;
    string design;
    int empID;
    int bSal;
}

class Program
{
    student, cs <- entity
    studentBL cs
}

using System;
namespace StudentMngmtSystem;
{
    public class StudentMngmtSystem
{
    int rollNo;

    //CLR properties
    public int rollNo
    {
        set
        {
            rollNo = value;
        }
        get
        {
            return rollNo;
        }
    }

    //Auto Implemented properties
    public string Name { get; set;}

    public string Address { get; set; }

    public int Phy
    {
        get
        {
            return Phy;

        }
        set
        {
            if(value >= 0 && value <= 100)
            {
                Phy=value;
            }
            else
            {
                throw new InvalidMarksException("Invalid Marks");
            }
        }
    }

    puclic int Maths
    {
        get
        {
            return Maths;
        }
        set
        {
            if(value >= 0 && value <= 100)
            {
                Maths=value;
            }
            else
            {
                throw new InvalidMarksException("Invalid Marks");
            }
            {
                Maths=value;
            }
        }
    }
}
}