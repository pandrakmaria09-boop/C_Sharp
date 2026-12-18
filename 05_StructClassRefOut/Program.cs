using System;
namespace _05_StructClassRefOut
{
    class Worker
    {
        private string surname;
        private int age;
        private double salary;
        private DateTime hireDate;

        public string Surname
        {
            get { return surname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("surname cannot be empty");
                }
                foreach (char c in value)
                {
                    if (!char.IsLetter(c) && c != ' ' && c != '.' && c != '-')
                    {
                        throw new Exception("surname and initials must contain only letters");
                    }
                }
                surname = value;
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 16 || value > 100)
                {
                    throw new Exception("age must be from 16 to 100");
                }
                age = value;
            }
        }

        public double Salary
        {
            get { return salary; }
            set
            {
                if (value <= 0)
                {
                    throw new Exception("salary must be greater than 0");
                }
                salary = value;
            }
        }

        public DateTime HireDate
        {
            get { return hireDate; }
            set
            {
                if (value > DateTime.Now)
                {
                    throw new Exception("hire date cannot be in the future");
                }
                hireDate = value;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Worker[] w = new Worker[5];
            int i = 0;

            while (i < 5)
            {
                try
                {
                    Worker x = new Worker();
                    Console.WriteLine($"worker {i + 1}");

                    Console.Write("surname and initials : ");
                    x.Surname = Console.ReadLine();

                    Console.Write("age : ");
                    x.Age = int.Parse(Console.ReadLine());

                    Console.Write("salary : ");
                    x.Salary = double.Parse(Console.ReadLine());

                    Console.Write("hire date (dd.mm.yyyy) : ");
                    x.HireDate = DateTime.Parse(Console.ReadLine());

                    w[i] = x;
                    i++;
                }
                catch (Exception e)
                {
                    Console.WriteLine($"error : {e.Message}");
                    Console.WriteLine("try again");
                }
            }


            Array.Sort(w, (a, b) => string.Compare(a.Surname, b.Surname));

            Console.WriteLine();
            foreach (Worker x in w)
            {
                Console.WriteLine($"{x.Surname}  {x.Age}  {x.Salary}  {x.HireDate.ToShortDateString()}");
            }

          
            int n = 0;
            while (true)
            {
                try
                {
                    Console.Write("\nenter experience (years) : ");
                    n = int.Parse(Console.ReadLine());
                    break;
                }
                catch (Exception)
                {
                    Console.WriteLine("error : experience must be an integer");
                }
            }

            Console.WriteLine($"workers with experience more than {n} years :");
            int k = 0;
            foreach (Worker x in w)
            {
                int exp = (DateTime.Now - x.HireDate).Days / 365;
                if (exp > n)
                {
                    Console.WriteLine(x.Surname);
                    k++;
                }
            }
            if (k == 0)
            {
                Console.WriteLine("no such workers");
            }
        }
    }
}