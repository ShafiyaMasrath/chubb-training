using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
     class Patient
    {
        public int PatientId { get; set; }
        public string Name { get; set; }

        public int NumberOfDay { get; set; }
        public int ChargePerDay { get; set; }
      public Patient(int patientId, string name, int numberOfDay, int chargePerDay)
        {
            PatientId = patientId;
            Name = name;
            NumberOfDay = numberOfDay;
            ChargePerDay = chargePerDay;
        }
        public Patient() { }
        public void ValidateAge(int age)
        {
            if(age<120 && age > 0)
            {
                Console.WriteLine("Valid Age");
            }
            else
            {
                Console.WriteLine("Invalid Age");   
            }

        }
        public void CalculateBill()
        {
            int totalBill = NumberOfDay * ChargePerDay;
            Console.WriteLine("Total Bill: " + totalBill);
        }
        public void DisplayPatientDetails()
        {
            Console.WriteLine("Patient ID: " + PatientId);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Number of Days: " + NumberOfDay);
            Console.WriteLine("Charge per Day: " + ChargePerDay);
        }
    }
}
