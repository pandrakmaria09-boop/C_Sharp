using System.Runtime.Intrinsics.Arm;
using System.Globalization;
using System.Text;

namespace _03_String
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            Console.InputEncoding = Encoding.Unicode; 


            // Task 1
            Console.Write("рядок: ");
            string text = Console.ReadLine();
            Console.Write("що вставити: ");
            string part = Console.ReadLine();
            Console.Write("позиція: ");
            int pos = int.Parse(Console.ReadLine());
            Console.WriteLine(text.Substring(0, pos) + part + text.Substring(pos));

            // Task 2
            Console.Write("фраза: ");
            string phrase = Console.ReadLine().ToLower();
            string clean = string.Join("", phrase.Split(new char[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries));
            string reverse = "";
            foreach (char letter in clean)
            {
                reverse = letter + reverse;
            }
            if (string.Compare(clean, reverse) == 0)
                Console.WriteLine("паліндром");
            else
                Console.WriteLine("не паліндром");

            // Task 3
            Console.Write("текст: ");
            string letters = Console.ReadLine();
            int lower = 0, upper = 0;
            foreach (char letter in letters)
            {
                if (Char.IsLower(letter)) lower++;
                if (Char.IsUpper(letter)) upper++;
            }
            Console.WriteLine($"малі: {100.0 * lower / letters.Length:f2}%");
            Console.WriteLine($"великі: {100.0 * upper / letters.Length:f2}%");

            // Task 4
            Console.Write("слова через пробіл: ");
            string[] words = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Console.Write("довжина слова: ");
            int length = int.Parse(Console.ReadLine());
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length == length && length >= 3)
                    words[i] = words[i].Substring(0, length - 3) + "$";
            }
            Console.WriteLine(string.Join(" ", words));

            // Task 5
            Console.Write("текст: ");
            string[] list = Console.ReadLine().Split(new char[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            Console.Write("номер слова: ");
            int number = int.Parse(Console.ReadLine());
            if (number >= 1 && number <= list.Length)
                Console.WriteLine(list[number - 1][0]);
            else
                Console.WriteLine("такого слова немає");

            // Task 6
            Console.Write("рядок: ");
            string line = Console.ReadLine();
            Console.WriteLine(string.Join("*", line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)));

            // Task 7
            StringBuilder builder = new StringBuilder();
            while (true)
            {
                Console.Write("слово: ");
                string word = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(word)) continue;

                if (builder.Length > 0) builder.Append(", ");
                builder.Append(word);

                if (word[word.Length - 1] == '.') break;
            }
            Console.WriteLine(builder);
        }
    }
}
