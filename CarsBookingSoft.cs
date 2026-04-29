using ConsoleApp71;

namespace meopw
{
    internal class program
    {
        
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            while (true)
            {
                Cars.DisplayCars();
                
                Console.WriteLine($"It will cost you {Cars.Cost(Cars.BookCar())}₴");
                Console.ReadLine();
                Console.Clear();
            }
        }
        
    }
    public class Cars
    {

        static List<Cars> carList = new List<Cars>(Cars.CarsInitialization());
        private string mark { get; set; }
        private string model { get; set; }
        private int year { get; set; }
        private int drivingCostPerHour { get; set; }
        private bool isAvaible { get; set; }


        public int Year
        {
            get { return year; }
            set
            {
                if (year < 1885)
                {
                    Console.WriteLine("Impossible");
                }
                else
                {
                    year = value;
                }
            }
        }
        public int DrivingCostPerHour
        {
            get
            {
                return drivingCostPerHour;
            }
            set
            {
                if (drivingCostPerHour < 0)
                {
                    Console.WriteLine("We want to make profit");

                }
                else
                {
                    drivingCostPerHour = value;
                }
            }
        }

        public Cars(string mark, string model, int year, int drivingCostPerHour, bool isAvaible)
        {
            this.mark = mark;
            this.model = model;
            this.year = year;
            this.drivingCostPerHour = drivingCostPerHour;
            this.isAvaible = isAvaible;
        }

        static public List<Cars> CarsInitialization()
        {
            Cars DaewooLanos = new Cars("Daewoo", "Lanos", 2008, 200, true);
            Cars Honda = new Cars("Honda", "Civic", 2024, 1000, true);
            Cars Mazda = new Cars("Mazda", "Miata", 2002, 500, true);
            Cars Nissan = new Cars("Nissan", "Skyline R34", 2000, 5000, true);
            Cars Volvo = new Cars("Volvo", "S60", 2010, 2000, true);

            List<Cars> cars = new List<Cars> { Volvo, Mazda, Nissan, Honda, DaewooLanos };
            return cars;
        }

        static public void DisplayCars()
        {
            Console.WriteLine("To see avaible options press O");

            ConsoleKeyInfo cki = Console.ReadKey();
            if (cki.Key == ConsoleKey.O)
            {
                int index = 0;
                Console.WriteLine("----------------------------------");
                string avability = "";
                foreach (var c in carList)
                {
                    index++;

                    if (c.isAvaible == true)
                    {
                        avability = "Yes";
                    }
                    else if (c.isAvaible == false)
                    {
                        avability = "No";
                    }
                    Console.WriteLine($"[{index}]");
                    Console.WriteLine($"Model: {c.mark} {c.model} \n Year: {c.Year} \n Price per hour: {c.drivingCostPerHour} \n Avaible: {avability}");
                    Console.WriteLine("------------------------------");

                }
            }
        }
        static public int BookCar()
        {
            Console.WriteLine("Pick a car");
            int pick = 0;

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out pick))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("We dont have this car");
                }
            }
            carList[pick - 1].isAvaible = false;
            Console.WriteLine($"You picked {carList[pick - 1].mark} {carList[pick - 1].model} ");
            return carList[pick - 1].DrivingCostPerHour;

        }
        static public int Cost(int cost)
        {
            Console.WriteLine("For how many hours do you want to book a car?");
            int hours = 0;

            while (hours <= 0)
            {
                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out hours))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid value");
                    }

                }
                if (hours <= 0)
                {
                    Console.WriteLine("Invalid value");
                }
            }
            int finalCost = cost * hours;
            return finalCost;
        }

    }
}