using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ques3
{
    class Person
    {
        private string name;
        private bool gender;
        private int age;
        private int std;
        private char div;
        private double marks;

        public Person() 
        {
            name = "";
            gender = true;
            age = 0;
            std = 1;
            div = 'A';
            marks = 0.0;
        }
        public Person(string name, bool gender, int age, int std, char div, double marks)
        {
            this.name = name;
            this.gender = gender;
            this.age = age;
            this.std = std;
            this.div = div;
            this.marks = marks;
        }
        public String GetName()
        {
            return name;
        }
        public void SetName()
        {
            this.name = name;
        }
        public bool GetGender()
        {
            return gender;
        }
        public void SetGender()
        {
            this.gender = gender;

        }
        public int GetAge()
        {
            return age;
        }
        public void SetAge()
        {
            this.age = age;
        }

        public int GetStd()
        {
            return std;
        }
        public void SetStd()
        {
            this.std = std;
        }
        public char GetDiv()
        {
            return div;
        }
        public void SetDiv()
        {
            this.div = div;
        }
        public double GetMarks()
        {
            return marks;
        }
        public void SetMarks()
        {
            this.marks = marks;
        }

        public void AcceptRecord()
        {
            Console.Write("Enter your name:");
            name = Console.ReadLine();

            Console.Write("Enter your gender Male or female :");
            gender = Convert.ToBoolean(Console.ReadLine());

            Console.Write("Enter your Age :");
            age = Convert.ToInt32(Console.ReadLine());

            Console.Write("your from which Standard :");
            std = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter your division :");
            div = Convert.ToChar(Console.ReadLine());

            Console.Write("Enter your Marks:");
            marks = Convert.ToDouble(Console.ReadLine());
        }

        public void PrintRecord()
        {
            Console.WriteLine($"Name = {name}");
            Console.WriteLine($"gender = {(gender ? "Male" : "Female")}");
            Console.WriteLine($"age = {age}");
            Console.WriteLine($"std = {std}");
            Console.WriteLine($"div = {div}");
            Console.WriteLine($"marks = {marks}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            p.AcceptRecord();
            p.PrintRecord();
        }

    }
}
