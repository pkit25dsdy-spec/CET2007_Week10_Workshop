using System;
using System.Globalization;

namespace CET2007_Week10_Workshop
{
    /// <summary>
    /// Represents a hotel room booking.
    /// </summary>
    public class Booking
    {
        /// <summary>Name of the guest.</summary>
        public string GuestName { get; }

        /// <summary>Number of the booked room.</summary>
        public int RoomNumber { get; }

        /// <summary>Check-in date.</summary>
        public DateTime CheckIn { get; }

        /// <summary>Check-out date.</summary>
        public DateTime CheckOut { get; }

        /// <summary>Total price of the stay.</summary>
        public double TotalPrice { get; }

        /// <summary>
        /// Creates a booking after validating its details.
        /// </summary>
        public Booking(string guestName, int roomNumber, DateTime checkIn,
                       DateTime checkOut, double totalPrice)
        {
            if (string.IsNullOrEmpty(guestName))
                throw new ArgumentException("Guest name is required.", nameof(guestName));
            if (roomNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(roomNumber), "Room number must be positive.");
            if (checkOut <= checkIn)
                throw new ArgumentOutOfRangeException(nameof(checkOut), "Check-out must be after check-in.");
            if (totalPrice < 0)
                throw new ArgumentOutOfRangeException(nameof(totalPrice), "Total price cannot be negative.");

            GuestName = guestName;
            RoomNumber = roomNumber;
            CheckIn = checkIn;
            CheckOut = checkOut;
            TotalPrice = totalPrice;
        }

        /// <summary>
        /// Returns a one-line summary of the booking.
        /// </summary>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "{0} – Room {1}, {2:dd/MM/yyyy} to {3:dd/MM/yyyy}, Total: £{4:F2}",
                GuestName, RoomNumber, CheckIn, CheckOut, TotalPrice);
        }
    }
}