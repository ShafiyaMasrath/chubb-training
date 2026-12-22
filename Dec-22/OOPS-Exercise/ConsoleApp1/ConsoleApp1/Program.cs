using ConsoleApp1;

Patient patient1 = new Patient(1, "John Doe", 5, 100);
Patient patient2 = new Patient();
patient2.PatientId = 2;
patient2.Name = "Jane Smith";
patient2.NumberOfDay = 3;
patient2.ChargePerDay = 150;
patient1.DisplayPatientDetails();
patient1.ValidateAge(25);
patient1.CalculateBill();
patient2.DisplayPatientDetails();
patient2.ValidateAge(130);
patient2.CalculateBill();
Patient patient3 = new Patient(3, "Alice Johnson", 7, 200);
patient3.DisplayPatientDetails();
patient3.ValidateAge(30);
patient3.CalculateBill();
Inventory inv = new Inventory();
inv.ItemId = 101;
inv.ItemName = "Laptop";
inv.DisplayItemDetails();
inv.AddItem(10);
inv.RemoveItem(5);
inv.AddItem(-3); // Invalid quantity
inv.DisplayItemDetails();
Vehcile vehicle = new Vehcile();
vehicle.VehicelNumber = 12345;
vehicle.Brand = "Toyota";
vehicle.Model = "Camry";
vehicle.start();
Vehcile car= new Car();
car.start();
Vehcile bike = new Bike();
bike.start();
Vehcile bus = new Bus();
bus.start();
Circle c = new Circle(5);
Rectangle r = new Rectangle(10, 5);
Square s = new Square(4);

Console.WriteLine("Circle Area: " + c.CalculateArea());
Console.WriteLine("Circle Perimeter: " + c.CalculatePerimeter());

Console.WriteLine("Rectangle Area: " + r.CalculateArea());
Console.WriteLine("Rectangle Perimeter: " + r.CalculatePerimeter());

Console.WriteLine("Square Area: " + s.CalculateArea());
Console.WriteLine("Square Perimeter: " + s.CalculatePerimeter());
FileManager manager = new FileManager();

IFileStorage local = new LocalFileStorage();
IFileStorage azure = new AzureFileStorage();
IFileStorage aws = new AwsFileStorage();

// Single file upload
manager.Upload(local, "notes.pdf");

// Multiple file upload
string[] files = { "file1.txt", "file2.pdf", "file3.docx" };

manager.Upload(azure, files);

// AWS upload
manager.Upload(aws, "image.png");
