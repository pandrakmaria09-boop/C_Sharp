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
            freezers[3] = new Freezer("samsung", 70, 65, -20, -30);
            freezers[4] = new Freezer("lg", -5, 50, -100, -25);

            for (int i = 0; i < freezers.Length; i++)
            {
                Console.WriteLine(freezers[i]);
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

            public Freezer() : this("unknown", 0, 0, 0, 0) { }

            public Freezer(string model) : this(model, 0, 0, 0, 0) { }

            public Freezer(string model, double length, double width) : this(model, length, width, -18, -24) { }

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
                        length = 0;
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
                        width = 0;
                }
            }

            public int MinTemperature
            {
                get { return minTemperature; }
                set
                {
                    if (value >= -60 && value <= 0)
                        minTemperature = value;
                    else
                        minTemperature = 0;
                }
            }

            public int MaxTemperature
            {
                get { return maxTemperature; }
                set
                {
                    if (value >= -60 && value <= 0)
                        maxTemperature = value;
                    else
                        maxTemperature = 0;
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
    
}
