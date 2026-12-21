using System;
using System.Collections.Generic;
using System.Linq;

namespace CET2007_Week10_Workshop
{
    /// <summary>Keeps room reservations in memory.</summary>
    public class InMemoryRoomAvailabilityService : IRoomAvailabilityService
    {
        /// <summary>All reservations made so far.</summary>
        public List<Booking> Reservations { get; } = new List<Booking>();

        /// <summary>Returns true if no reservation overlaps the dates.</summary>
        public bool IsRoomAvailable(int roomNumber, DateTime checkIn, DateTime checkOut)
        {
            return !Reservations.Any(r => r.RoomNumber == roomNumber
                                          && checkIn < r.CheckOut
                                          && checkOut > r.CheckIn);
        }

        /// <summary>Reserves the room, or throws if it is taken.</summary>
        public void ReserveRoom(int roomNumber, DateTime checkIn, DateTime checkOut)
        {
            if (!IsRoomAvailable(roomNumber, checkIn, checkOut))
                throw new InvalidOperationException("Room is not available.");

            // Placeholder name, because Booking rejects an empty one
            Reservations.Add(new Booking("Reserved", roomNumber, checkIn, checkOut, 0));
        }
    }

    /// <summary>Pretends to take payments.</summary>
    public class FakePaymentService : IPaymentService
    {
        /// <summary>True once a charge has been made.</summary>
        public bool WasCharged { get; private set; }

        /// <summary>The last amount charged.</summary>
        public double LastAmount { get; private set; }

        /// <summary>Validates the details and records the charge.</summary>
        public void Charge(string cardNumber, double amount)
        {
            if (string.IsNullOrWhiteSpace(cardNumber))
                throw new ArgumentException("Card number is required.", nameof(cardNumber));
            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

            WasCharged = true;
            LastAmount = amount;
        }
    }

    /// <summary>Prints confirmations to the console.</summary>
    public class ConsoleNotificationService : INotificationService
    {
        /// <summary>Prints the booking confirmation.</summary>
        public void SendBookingConfirmation(string email, Booking booking)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.", nameof(email));
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            Console.WriteLine($"Sending confirmation to {email}...");
            Console.WriteLine($"Booking details: {booking}");
        }
    }
}
