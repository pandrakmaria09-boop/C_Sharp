namespace _04_IntroToOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Freezer[] freezers = new Freezer[5];
            freezers[0] = new Freezer();
            freezers[1] = new Freezer("bosch");
            freezers[2] = new Freezer("atlant", 60, 55);
            freezers[3] = new Freezer("samsung", 70, 65, -30, -20);
            freezers[4] = new Freezer("lg", -5, 50, -100, -18);

            string line = "+----+------------+------------+------------+----------------+----------------+";

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(line);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("| {0,-2} | {1,-10} | {2,-10} | {3,-10} | {4,-14} | {5,-14} |",
                "no", "model", "length, cm", "width, cm", "min temp, C", "max temp, C");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(line);

            for (int i = 0; i < freezers.Length; i++)
            {
                if (i % 2 == 0)
                    Console.ForegroundColor = ConsoleColor.Green;
                else
                    Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("| {0,-2} | {1,-10} | {2,-10} | {3,-10} | {4,-14} | {5,-14} |",
                    i + 1,
                    freezers[i].Model,
                    freezers[i].Length,
                    freezers[i].Width,
                    freezers[i].MinTemperature,
                    freezers[i].MaxTemperature);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(line);
            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(freezers[2]);
            Console.ResetColor();
        }
    }

    partial class Freezer
    {
        private string model;
        private double length;
        private double width;
        private int minTemperature;
        private int maxTemperature;

        private static int count;
        private static string manufacturer;

        static Freezer()
        {
            count = 0;
            manufacturer = "polar";
        }

        public Freezer() : this("unknown", 60, 55, -24, -18) { }

        public Freezer(string model) : this(model, 60, 55, -24, -18) { }

        public Freezer(string model, double length, double width) : this(model, length, width, -24, -18) { }

        public Freezer(string model, double length, double width, int minTemperature, int maxTemperature)
        {
            Model = model;
            Length = length;
            Width = width;
            MinTemperature = minTemperature;
            MaxTemperature = maxTemperature;
            count++;
        }

        public string Model
        {
            get { return model; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    model = value;
                else
                    model = "unknown";
            }
        }

        public double Length
        {
            get { return length; }
            set
            {
                if (value > 0)
                    length = value;
                else
                    length = 60;
            }
        }

        public double Width
        {
            get { return width; }
            set
            {
                if (value > 0)
                    width = value;
                else
                    width = 55;
            }
        }

        public int MinTemperature
        {
            get { return minTemperature; }
            set
            {
                if (value >= -60 && value <= -10)
                    minTemperature = value;
                else
                    minTemperature = -24;
            }
        }

        public int MaxTemperature
        {
            get { return maxTemperature; }
            set
            {
                if (value >= -60 && value <= -10)
                    maxTemperature = value;
                else
                    maxTemperature = -18;
            }
        }
    }

    partial class Freezer
    {
        public override string ToString()
        {
            return "model: " + Model +
                   ", length: " + Length + " cm" +
                   ", width: " + Width + " cm" +
                   ", min temperature: " + MinTemperature + " C" +
                   ", max temperature: " + MaxTemperature + " C" +
                   ", manufacturer: " + manufacturer +
                   ", total freezers: " + count;
        }
    }
}