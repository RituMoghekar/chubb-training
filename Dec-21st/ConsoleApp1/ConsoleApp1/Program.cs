using ConsoleApp1;

public class Program
{
    public static void Main(string[] args) // entry point of the app
    {
       Employee emp = new Employee();
        //emp.Id = 87678; -- setter
        //emp.Name = "Rohit";
        //emp.Department = "IT";
        //emp.Salary = 60000;

        //emp.DisplayDetails();

        //Calculator calc = new Calculator();
        //calc.Add(10, 20);
        //calc.Subtract(20, 10);
        //calc.Multiply(10, 20);  
        //calc.Divide(20, 10);


        //Student Management
        Student s1 = new Student();
        s1.StudentId = 101;
        s1.Name = "Ravi";
        s1.Marks1 = 80;
        s1.Marks2 = 90;
        s1.Marks3 = 85;

        Student s2 = new Student();
        s2.StudentId = 102;
        s2.Name = "Priya";
        s2.Marks1 = 75;
        s2.Marks2 = 88;
        s2.Marks3 = 92;

        s1.DisplayDetails();
        Console.WriteLine();

        s2.DisplayDetails();
        Console.WriteLine("--------------------------------------------------");

        //Rectangle
        Rectangle r1 = new Rectangle();
        r1.Length = 10;
        r1.Width = 5;

        Rectangle r2 = new Rectangle();
        r2.Length = 8;
        r2.Width = 4;

        Console.WriteLine("Rectangle 1");
        Console.WriteLine($"Area: {r1.CalculateArea()}");
        Console.WriteLine($"Perimeter: {r1.CalculatePerimeter()}");

        Console.WriteLine("\nRectangle 2");
        Console.WriteLine($"Area: {r2.CalculateArea()}");
        Console.WriteLine($"Perimeter: {r2.CalculatePerimeter()}");
        Console.WriteLine("--------------------------------------------------");


        //Vehicle Management
        Vehicle v1 = new Vehicle();
        v1.RegistrationNumber = "TS09AB1234";
        v1.Brand = "Honda";
        v1.Model = "City";
        v1.Speed = 40;

        Vehicle v2 = new Vehicle();
        v2.RegistrationNumber = "TS10CD5678";
        v2.Brand = "Hyundai";
        v2.Model = "Creta";
        v2.Speed = 60;

        v1.Accelerate(20);
        v1.Brake(10);

        v2.Accelerate(30);
        v2.Brake(100);

        Console.WriteLine("Vehicle 1");
        v1.DisplayDetails();

        Console.WriteLine("\nVehicle 2");
        v2.DisplayDetails();
        Console.WriteLine("--------------------------------------------------");

        //Library Management
        Book b1 = new Book();
        b1.BookId = 1;
        b1.Title = "Wings of Fire";
        b1.Author = "A.P.J. Abdul Kalam";
        b1.IsAvailable = true;

        Book b2 = new Book();
        b2.BookId = 2;
        b2.Title = "The Alchemist";
        b2.Author = "Paulo Coelho";
        b2.IsAvailable = true;

        Book b3 = new Book();
        b3.BookId = 3;
        b3.Title = "Harry Potter";
        b3.Author = "J.K. Rowling";
        b3.IsAvailable = true;

        b1.BorrowBook();
        b2.BorrowBook();

        Console.WriteLine("\nBook Details:");
        b1.DisplayDetails();
        Console.WriteLine();

        b2.DisplayDetails();
        Console.WriteLine();

        b3.DisplayDetails();

        Console.WriteLine("\nReturning Book 1:");
        b1.ReturnBook();

        b1.DisplayDetails();
        Console.WriteLine("--------------------------------------------------");

        //Hotel Room Management
        HotelRoom room1 = new HotelRoom();
        room1.RoomNumber = 101;
        room1.RoomType = "Single";
        room1.PricePerNight = 1500;
        room1.IsOccupied = false;

        HotelRoom room2 = new HotelRoom();
        room2.RoomNumber = 102;
        room2.RoomType = "Double";
        room2.PricePerNight = 2500;
        room2.IsOccupied = false;

        room1.CheckIn();
        room2.CheckIn();

        Console.WriteLine("\nRoom 1 Details:");
        room1.DisplayDetails();

        Console.WriteLine("Bill for 3 nights: " + room1.CalculateBill(3));

        Console.WriteLine("\nRoom 2 Details:");
        room2.DisplayDetails();

        Console.WriteLine("Bill for 2 nights: " + room2.CalculateBill(2));

        Console.WriteLine("\nChecking out:");
        room1.CheckOut();

        room1.DisplayDetails();
    }

}
