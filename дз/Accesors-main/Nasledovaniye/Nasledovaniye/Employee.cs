using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nasledovaniye
{
    class Employee : Person
    {

        public string company;
        private int salary;
        private int age;

        public int Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                {
                    salary = 0;
                }
                else if (value > 1000000)
                {
                    salary = 1000000;
                }
                else
                {
                    salary = value;
                }
            }
        }

        public new int Age
        {
            get { return age; }
            set
            {
                if (value < 18)
                {
                    age = 18;
                }
                else if (value > 65)
                {
                    age = 65;
                }
                else
                {
                    age = value;
                }
            }
        }

        public Employee() { }

        public Employee(string name, int age, string company) : base(name, age)
        {
            this.company = company;
            this.Age = age;
            Console.WriteLine("Срабатывание конструктора Employee(string name, int age, string company)");
        }

        public Employee(string name, int age, string company, int salary) : this(name, age, company)
        {
            this.Salary = salary;
            Console.WriteLine("Срабатывание конструктора Employee(string name, int age, string company, int salary)");
        }
    }

    class Employee2 : Employee
    {
        public int salary { get; set; }
        public Employee2(int salary)
        {
            this.salary = salary;
        }
    }
}