using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exercises
{
    internal class Exercise_3
    {
        Queue<Ticket> pendingTickets = new Queue<Ticket>();

        Stack<Ticket> resolvedTickets = new Stack<Ticket>();

        // Initialize tickets
        public  Exercise_3()
        {
            pendingTickets.Enqueue(new Ticket { TicketId = 101, Description = "Password reset", Status = "Pending" });
            pendingTickets.Enqueue(new Ticket { TicketId = 102, Description = "Network issue", Status = "Pending" });
            pendingTickets.Enqueue(new Ticket { TicketId = 103, Description = "Software installation", Status = "Pending" });
            pendingTickets.Enqueue(new Ticket { TicketId = 104, Description = "Printer issue", Status = "Pending" });
            pendingTickets.Enqueue(new Ticket { TicketId = 105, Description = "Email configuration", Status = "Pending" });
        }

        // 1. Add new tickets to the queue
        public void AddTicket(Ticket ticket)
        {
            pendingTickets.Enqueue(ticket);
            Console.WriteLine("Ticket added successfully");
        }

        // 2 and 3. Process ticket in FIFO order and change status
        public void ProcessTicket()
        {
            if (pendingTickets.Count > 0)
            {
                Ticket ticket = pendingTickets.Dequeue();

                ticket.Status = "Resolved";

                Console.WriteLine("Processed Ticket: " + ticket.Description);

                // 4. Move resolved ticket into stack
                resolvedTickets.Push(ticket);
            }
            else
            {
                Console.WriteLine("No pending tickets");
            }
        }

        // 5. Display all pending tickets
        public void DisplayPendingTickets()
        {
            foreach (Ticket ticket in pendingTickets)
            {
                Console.WriteLine(ticket.TicketId + " " + ticket.Description + " " + ticket.Status);
            }
        }

        // 6. Display most recently resolved ticket without removing it
        public void DisplayLatestResolvedTicket()
        {
            if (resolvedTickets.Count > 0)
            {
                Ticket ticket = resolvedTickets.Peek();

                Console.WriteLine(ticket.TicketId + " " + ticket.Description + " " + ticket.Status);
            }
            else
            {
                Console.WriteLine("No resolved tickets");
            }
        }

        // 7. Reopen most recently resolved ticket
        public void ReopenTicket()
        {
            if (resolvedTickets.Count > 0)
            {
                Ticket ticket = resolvedTickets.Pop();

                ticket.Status = "Pending";

                pendingTickets.Enqueue(ticket);

                Console.WriteLine("Ticket reopened successfully");
            }
            else
            {
                Console.WriteLine("No resolved tickets to reopen");
            }
        }

        // 8. Display pending and resolved ticket counts
        public void DisplayTicketCounts()
        {
            Console.WriteLine("Pending Tickets: " + pendingTickets.Count);

            Console.WriteLine("Resolved Tickets: " + resolvedTickets.Count);
        }
    }
}
