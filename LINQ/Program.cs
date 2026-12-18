namespace LINQ;

class Program
{
    static void Main(string[] args)
    {
        //task 1
        int[] numbers = { 3, 8, 5, 12, 7, 2 };

        List<int> numbersList = numbers
            .Where(x => x % 2 == 0)
            .Select(x => x * x)
            .ToList();
        
        foreach (int number in numbersList)
            Console.Write(number + " ");
        Console.WriteLine();
        
        Console.WriteLine();
        
        //task 2
        var flights = new List<Flight>
        {
            new Flight { To = "Paris", Hours = 5, Price = 180 },
            new Flight { To = "Rome", Hours = 4, Price = 140 },
            new Flight { To = "Dubai", Hours = 3, Price = 210 },
            new Flight { To = "Tbilisi", Hours = 1, Price = 90 },
            new Flight { To = "Athens", Hours = 3, Price = 160 },
            new Flight { To = "London", Hours = 6, Price = 250 },
        };
        
        var filteredFlights = flights
            .Where(x => x.Hours <= 4 && x.Price < 200)
            .Select(x => $"{x.To}: {x.Price}")
            .ToList();
        
        Console.WriteLine("Method Syntax");
        foreach (var flight in filteredFlights)
            Console.WriteLine(flight);
        Console.WriteLine();
        
        var filteredFlights2 = 
            from x in flights
            where x.Hours <= 4 && x.Price < 200
            select $"{x.To}: {x.Price}";
        
        Console.WriteLine("Query Syntax");
        foreach (var flight in filteredFlights2)
            Console.WriteLine(flight);
        Console.WriteLine();
        
        //task 3
        int[] celsius = { -5, 10, 30, 20, 25 };
        
        var result = 
            from c in celsius
            let f= c * 9 / 5 + 32
            where f > 60
            select $"{c}C = {f}F";
        
        Console.WriteLine("Query Syntax");
        Console.WriteLine(string.Join(", ", result));
        
        var result2 = celsius
            .Select(x => new
            {
                Celsius = x,
                Fahrenheit = x * 9 / 5 + 32
            })
            .Where(x => x.Fahrenheit > 60)
            .Select(x => $"{x.Celsius}C = {x.Fahrenheit}F");
        
        
        Console.WriteLine("Method Syntax");
        Console.WriteLine(string.Join(", ", result2));
        
        //task 4
        var phones = new List<Phone>
        {
            new Phone { Model = "Galaxy S24", Brand = "Samsung", Price = 800 },
            new Phone { Model = "Galaxy A55", Brand = "Samsung", Price = 400 },
            new Phone { Model = "iPhone 15", Brand = "Apple", Price = 900 },
            new Phone { Model = "iPhone SE", Brand = "Apple", Price = 430 },
            new Phone { Model = "Pixel 8a", Brand = "Google", Price = 500 },
            new Phone { Model = "Redmi Note 13", Brand = "Xiaomi", Price = 250 },
        };

        Console.WriteLine(string.Join(", ", Search(phones, "Apple", null)));
        Console.WriteLine(string.Join(", ", Search(phones, null, 450)));
        Console.WriteLine(string.Join(", ", Search(phones, "Samsung", 500)));
        Console.WriteLine(string.Join(", ", Search(phones, null, null)));
    }

    static IEnumerable<string> Search(
        List<Phone> phones,
        string brand,
        int? maxPrice)
    {
        IEnumerable<Phone> q = phones;
        
        if (brand != null)
        {
            q = q.Where(x => x.Brand == brand);
        }

        if (maxPrice != null)
        {
            q = q.Where(x => x.Price <= maxPrice);
        }
        
        return q.Select(x => x.Model);
    }
}
class Flight
{
    public string To { get; set; }
    public int Hours { get; set; }
    public int Price { get; set; }
}

class Phone
{
    public string Model { get; set; }
    public string Brand { get; set; }
    public int Price { get; set; }
}