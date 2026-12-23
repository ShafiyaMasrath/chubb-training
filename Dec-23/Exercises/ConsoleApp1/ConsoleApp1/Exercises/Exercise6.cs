using System;
using System.Collections.Generic;

namespace ConsoleApp1.Exercises
{
    class SupportTicket
    {
        public int TicketId { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public string Status { get; set; }
    }

    internal class Exercise6
    {
        public void Run()
        {
            List<SupportTicket> tickets = new List<SupportTicket>()
            {
                new SupportTicket { TicketId=1, Description="Server Down", Priority=1, Status="Open" },
                new SupportTicket { TicketId=2, Description="Login Issue", Priority=2, Status="Open" },
                new SupportTicket { TicketId=3, Description="UI Bug", Priority=3, Status="Closed" },
                new SupportTicket { TicketId=4, Description="Slow Loading", Priority=4, Status="Open" },
                new SupportTicket { TicketId=5, Description="Other Issue", Priority=5, Status="Open" }
            };

            foreach (var ticket in tickets)
            {
                string classification = ticket.Priority switch
                {
                    1 => "Critical",
                    2 => "High",
                    3 => "Medium",
                    4 => "Low",
                    _ => "Invalid"
                };

                Console.WriteLine(ticket.Description + " - " + classification);
            }

            Console.WriteLine("\nProperty Pattern Matching:");

            foreach (var ticket in tickets)
            {
                if (ticket is { Priority: 1, Status: "Open" })
                {
                    Console.WriteLine("Critical Open Ticket: " + ticket.Description);
                }
            }

            Console.WriteLine("\nNull Pattern Matching:");

            SupportTicket missingTicket = null;

            if (missingTicket is null)
            {
                Console.WriteLine("Ticket is not available");
            }
            else
            {
                Console.WriteLine(missingTicket.Description);
            }
        }
    }
}