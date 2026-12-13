namespace _02_Arrays
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Random random = new Random();
            void PrintArr(string text, int[] arr)
            {
                Console.Write(text + " ");
                foreach (var elem in arr)
                {
                    Console.Write(elem + " ");
                }
                Console.WriteLine();
            }

            // 1
            int[] arr1 = [1, 2, 3, 2, 5, 7, 1, 8];
            PrintArr("масив :", arr1);
            int par = 0, nepar = 0, unik = 0;

            for (int i = 0; i < arr1.Length; i++)
            {
                if (arr1[i] % 2 == 0) par++;
                else nepar++;

                int count = 0;
                for (int j = 0; j < arr1.Length; j++)
                {
                    if (arr1[j] == arr1[i]) count++;
                }
                if (count == 1) unik++;
            }
            Console.WriteLine($"парних --> {par}");
            Console.WriteLine($"непарних --> {nepar}");
            Console.WriteLine($"унікальних --> {unik}");

            // 2
            int[] arr2 = [3, 9, 1, 7, 4, 12, 6];
            PrintArr("масив :", arr2);
            Console.Write("введіть число: ");
            int n = int.Parse(Console.ReadLine()!);
            int less = 0;

            foreach (int elem in arr2)
            {
                if (elem < n) less++;
            }
            Console.WriteLine($"менших за {n} --> {less}");

            // 3
            int[] A = new int[5];
            double[,] B = new double[3, 4];

            for (int i = 0; i < A.Length; i++)
            {
                Console.Write("введіть число: ");
                A[i] = int.Parse(Console.ReadLine()!);
            }
            PrintArr("масив а :", A);

            Console.WriteLine("масив в :");
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j++)
                {
                    B[i, j] = Math.Round(random.NextDouble() * 10, 2);
                    Console.Write(B[i, j] + " ");
                }
                Console.WriteLine();
            }

            double max = A.Max(), min = A.Min(), sum = A.Sum(), dob = 1;
            int sumPar = 0;

            foreach (int elem in A)
            {
                dob *= elem;
                if (elem % 2 == 0) sumPar += elem;
            }
            foreach (double elem in B)
            {
                if (elem > max) max = elem;
                if (elem < min) min = elem;
                sum += elem;
                dob *= elem;
            }

            double sumStovp = 0;
            for (int i = 0; i < B.GetLength(0); i++)
            {
                for (int j = 0; j < B.GetLength(1); j += 2)
                {
                    sumStovp += B[i, j];
                }
            }
            Console.WriteLine($"max --> {max}");
            Console.WriteLine($"min --> {min}");
            Console.WriteLine($"сума --> {Math.Round(sum, 2)}");
            Console.WriteLine($"добуток --> {dob}");
            Console.WriteLine($"сума парних а --> {sumPar}");
            Console.WriteLine($"сума непарних стовпців в --> {Math.Round(sumStovp, 2)}");

            // 4
            int[,] m = new int[5, 5];
            int[] arr4 = new int[25];
            int t = 0;

            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    m[i, j] = random.Next(-100, 101);
                    arr4[t] = m[i, j];
                    t++;
                    Console.Write(m[i, j] + " ");
                }
                Console.WriteLine();
            }

            int start = Array.IndexOf(arr4, arr4.Min());
            int end = Array.IndexOf(arr4, arr4.Max());
            if (start > end)
            {
                int temp = start;
                start = end;
                end = temp;
            }

            int sum4 = 0;
            for (int i = start + 1; i < end; i++)
            {
                sum4 += arr4[i];
            }
            Console.WriteLine($"сума між min і max --> {sum4}");

            // 5
            int[] arr5 = [3, 8, 4, 8, 10];
            PrintArr("масив :", arr5);
            int min5 = arr5.Min();
            int k5 = 0;

            foreach (int elem in arr5)
            {
                if (elem - min5 == 5) k5++;
            }
            Console.WriteLine($"кількість --> {k5}");
        }








    }
}
