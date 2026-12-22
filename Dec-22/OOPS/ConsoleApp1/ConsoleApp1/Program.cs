using ConsoleApp1;

class Program
{
    public static void Main(string[] args)
    {
      Report report1=new PdfReport();
        report1.Title = "Sales Report";
        report1.DisplayTitle();
        report1.Generate();
        Report report2 = new ExcelReport();
        report2.Title = "Inventory Report";
        report2.DisplayTitle();
        report2.Generate();
        Report report3 = new CsvReport();
        report3.Title = "Customer Report";
        report3.DisplayTitle();
        report3.Generate();
        INotification notification;
        notification= new EmailNotification();
        notification.Send("Hello, this is an email notification.");
        notification = new SmsNotification();
        notification.Send("Hello, this is an SMS notification.");
        notification = new WhatsAppNotification();
        notification.Send("Hello, this is a WhatsApp notification.");
        Employee emp1 = new Employee();
        Employee emp2 = new Employee();
        Console.WriteLine(emp1== emp2);

       Car c= new Car();
        c.StartCar();
        c.StopCar();

    }
}