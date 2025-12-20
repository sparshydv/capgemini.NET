using System;
using System.Xml.Schema;
namespace StudentMngmtSystem
{
    public class StudentBL
    {

        //CLR properties
        public StudentBL()
        {
            
        }
        public void AcceptStudentDetails()
        {
            System.Console.WriteLine("   Student Management System    ");
            System.Console.WriteLine("-------------------------------");

            Console.WriteLine("Enter Roll No:");
            sObj.RollNo=Int32.Parse(Console.ReadLine());
            Console.WriteLine("Enter Name:");
            sObj.Name=Console.ReadLine();
            Console.WriteLine("Enter Address:");
            sObj.Address=Console.ReadLine();
            Console.WriteLine("Enter Physics Marks:");
            sObj.Phy=Int32.Parse(Console.ReadLine());
            Console.WriteLine("Enter Maths Marks:");
            sObj.Maths=Int32.Parse(Console.ReadLine());


            
        }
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
        public string Name { get; set; }

        public string Address { get; set; }

        private int phy;
        public int Phy
        {
            get
            {
                return phy;

            }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    phy = value;
                }
                else
                {
                    throw new InvalidMarksException("Invalid Marks");
                }
            }
        }

        private int maths;
        public int Maths
        {
            get
            {
                return maths;
            }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    maths = value;
                }
                else
                {
                    throw new InvalidMarksException("Invalid Marks");
                }
            }
        }
    }
}