using C_;
using System.Runtime.InteropServices;

public class Program
{
    public static void Main(string[] args)
    {



        Employee emp = new Employee();
        emp.Id = 1;
        emp.Name = "John Doe";
        emp.Department = "IT";
        emp.salary = 50000;
        emp.DisplayEmployeeDetails();
        Calculator calc= new Calculator();
        calc.a = 8;
        calc.b = 4;
        calc.add();
        calc.subtract();
        calc.multiply();
        calc.divide();

        student stu = new student();
        stu.StudentId = 1;
        stu.Name = "Alice";
        stu.Marks1 = 85;
        stu.Marks2 = 90;
        stu.Marks3 = 78;
        stu.DisplayStudentDetails();
        stu.CalculateTotal();
        stu.CalculateAverage();
        stu.StudentId = 2;
        stu.Name = "John";
        stu.Marks1 = 90;
        stu.Marks2 = 85;
        stu.Marks3 = 98;
        stu.DisplayStudentDetails();
        stu.CalculateTotal();
        stu.CalculateAverage();

        Rectangle rectangle = new Rectangle();  
        rectangle.Length = 5.0;
        rectangle.Width = 3.0;
        rectangle.CalculateArea();
        rectangle.CalculatePerimeter();
        rectangle.Length = 7.5;
        rectangle.Width = 4.2;
        rectangle.CalculateArea();
        rectangle.CalculatePerimeter();

        Vehicle vehicle = new Vehicle();
        vehicle.RegistrationNumber = 56789;
        vehicle.Model = "Camry";
        vehicle.Brand = "Toyota";
        vehicle.speed = 70;
        vehicle.Accelerate(40);
        vehicle.brake(30);
        vehicle.DisplayVehicleDetails();
        vehicle.RegistrationNumber = 98765;
        vehicle.Model = "Civic";
        vehicle.Brand = "Honda";
        vehicle.speed = 60;
        vehicle.Accelerate(50);
        vehicle.brake(20);
        vehicle.DisplayVehicleDetails();

        Book book = new Book();
        book.BookId = 1;    
        book.Title = "The Great Gatsby";
        book.Author = "F. Scott Fitzgerald";
        book.IsAvailable = true;
        book.ReturnBook();
        book.BorrowBook();
        book.DisplayBookDetails();
        book.BookId = 2;
        book.Title = "To Kill a Mockingbird";
        book.Author = "Harper Lee";
        book.IsAvailable = false;
        book.BorrowBook();
        book.DisplayBookDetails();

        HotelRoom hotelRoom = new HotelRoom();
        hotelRoom.RoomNumber = 101;
        hotelRoom.RoomType = "Deluxe";
        hotelRoom.IsOccupied = true;
        hotelRoom.PricePerNight = 5000;
        hotelRoom.CheckIn();
        hotelRoom.CheckOut();
        hotelRoom.CalculateBill(3);
        hotelRoom.DisplayRoomDetails();
        hotelRoom.RoomNumber = 202;
        hotelRoom.RoomType = "Suite";
        hotelRoom.IsOccupied = false;
        hotelRoom.PricePerNight = 4000;
        hotelRoom.CheckIn();
        hotelRoom.CheckOut();
        hotelRoom.CalculateBill(2);
        hotelRoom.DisplayRoomDetails();

    }
}
