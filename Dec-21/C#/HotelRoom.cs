using System;
using System.Collections.Generic;
using System.Text;

namespace C_
{
    internal class HotelRoom
    {
        public int RoomNumber{ get; set; }
        public string RoomType { get; set; }
        public int PricePerNight { get; set; }
        public bool IsOccupied { get; set; }
        public void CheckIn()
        {
            if (!IsOccupied)
            {
                IsOccupied = true;
                Console.WriteLine($"Room {RoomNumber} has been checked in.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already occupied.");
            }
        }
        public void CheckOut()
        {
            if (IsOccupied)
            {
                IsOccupied = false;
                Console.WriteLine($"Room {RoomNumber} has been checked out.");
            }
            else
            {
                Console.WriteLine($"Room {RoomNumber} is already vacant.");
            }
        }
        public void CalculateBill(int nightsStayed)
        {
            int totalBill = PricePerNight * nightsStayed;
            Console.WriteLine($"Total bill for {nightsStayed} nights in room {RoomNumber}: ${totalBill}");
        }
        public void DisplayRoomDetails()
        {
            Console.WriteLine($"Room Number: {RoomNumber}");
            Console.WriteLine($"Room Type: {RoomType}");
            Console.WriteLine($"Price Per Night: ${PricePerNight}");
            Console.WriteLine($"Occupancy Status: {(IsOccupied ? "Occupied" : "Vacant")}");
        }
    }
}
