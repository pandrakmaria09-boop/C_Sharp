using System.Text;

namespace _01_Intro
{
    internal class Program
    {
        static void Task1()
        {
            Console.WriteLine("It's easy to win forgiveness for being wrong;");
            Console.WriteLine("being right is what gets you into real trouble.");
            Console.WriteLine("Bjarne Stroustrup");
        }


        static void Task2()
        {
            Console.WriteLine("введіть 5 чисел але кожне з нового рядка ");
            int x = int.Parse(Console.ReadLine()!);
            long s = x, d = x;
            int max = x, min = x;
            int i = 1;
            while (i < 5)
            {
                x = int.Parse(Console.ReadLine()!);
                s += x;
                d *= x;
                if (x > max)
                    max = x;
                if (x < min)
                    min = x;
                i++;
            }
            Console.WriteLine($"сума: {s}");
            Console.WriteLine($"макс: {max}");
            Console.WriteLine($"міні: {min}");
            Console.WriteLine($"множення: {d}");
        }

        static void Task3()
        {
            Console.Write("введіть 6ти значне число: ");
            string n = Console.ReadLine()!;
            if (n.Length != 6 || !int.TryParse(n, out int x) || x < 100000)
            {
                Console.WriteLine("це не 6ти знач. число");
                return;
            }
            int i = n.Length - 1;
            while (i >= 0)
            {
                Console.Write(n[i]);
                i--;
            }
            Console.WriteLine();
        }

        static void Task4()
        {
            Console.Write("почат діапазону: ");
            int p = int.Parse(Console.ReadLine()!);
            Console.Write("кінець діапазону: ");
            int k = int.Parse(Console.ReadLine()!);

            long a = 0, b = 1;
            string r = "";
            while (a <= k)
            {
                if (a >= p)
                {
                    Console.Write(r + a);
                    r = ", ";
                }
                long t = a + b;
                a = b;
                b = t;
            }
            Console.WriteLine();
        }

        static void Task5()
        {
            Console.Write("A = ");
            int a = int.Parse(Console.ReadLine()!);
            Console.Write("B = ");
            int b = int.Parse(Console.ReadLine()!);
            if (a <= 0 || a >= b)
            {
                Console.WriteLine("має бути 0 < A < B");
                return;
            }
            while (a <= b)
            {
                int i = 0;
                while (i < a)
                {
                    Console.Write(a + " ");
                    i++;
                }
                Console.WriteLine();
                a++;
            }
        }

        static void Task6()
        {
            Console.Write("довжина лінії: ");
            int n = int.Parse(Console.ReadLine()!);
            Console.Write("символ: ");
            char c = Console.ReadLine()![0];
            Console.Write("напрямок (1 - гориз., 2 - вертик.): ");
            string d = Console.ReadLine()!;

            int i = 0;
            while (i < n)
            {
                if (d == "1")
                    Console.Write(c);
                else
                    Console.WriteLine(c);
                i++;
            }
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("виберіть номер завдання від 1 до 6: ");
            string n = Console.ReadLine()!;

            switch (n)
            {
                case "1": Task1(); break;
                case "2": Task2(); break;
                case "3": Task3(); break;
                case "4": Task4(); break;
                case "5": Task5(); break;
                case "6": Task6(); break;
                default: Console.WriteLine("помилка"); break;
            }
        }
    }
}
