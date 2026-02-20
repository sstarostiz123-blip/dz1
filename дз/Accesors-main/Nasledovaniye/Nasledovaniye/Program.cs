using System.Text;

namespace Nasledovaniye
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Employee tom = new Employee("Tom", 17, "Microsoft");
            Console.WriteLine($"Имя: {tom.name}, Возраст: {tom.Age}, Компания: {tom.company}");

            Console.WriteLine();

            Employee bob = new Employee("Bob", 70, "Google", 1500000);
            Console.WriteLine($"Имя: {bob.name}, Возраст: {bob.Age}, Компания: {bob.company}, Зарплата: {bob.Salary}");

            Console.WriteLine();

            bob.Salary = -5000;
            Console.WriteLine($"Зарплата Bob после попытки установить отрицательное значение: {bob.Salary}");
        }
    }
}