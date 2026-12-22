using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class HotelRoom
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public double PricePerNight { get; set; }
        public bool IsOccupied { get; set; }

        public void CheckIn()
        {
            if (!IsOccupied)
            {
                IsOccupied = true;
                Console.WriteLine("Check-in successful for room " + RoomNumber);
            }
            else
            {
                Console.WriteLine("Room is already occupied.");
            }
        }

        public void CheckOut()
        {
            IsOccupied = false;
            Console.WriteLine("Check-out successful for room " + RoomNumber);
        }

        public double CalculateBill(int nights)
        {
            return PricePerNight * nights;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Room Number: " + RoomNumber);
            Console.WriteLine("Room Type: " + RoomType);
            Console.WriteLine("Price Per Night: " + PricePerNight);
            Console.WriteLine("Occupied: " + IsOccupied);
        }
    
}
}
