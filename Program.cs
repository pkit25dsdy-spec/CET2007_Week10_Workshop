using System;
using System.Text;

namespace CET2007_Week10_Workshop
{
    /// <summary>Entry point of the application.</summary>
    public class Program
    {
        /// <summary>Runs a sample booking.</summary>
        public static void Main(string[] args)
        {
            // Lets the console show the £ sign correctly
            Console.OutputEncoding = Encoding.UTF8;

            // Create the three services and the booking service
            var rooms = new InMemoryRoomAvailabilityService();
            var payment = new FakePaymentService();
            var notification = new ConsoleNotificationService();
            var hotel = new HotelBookingService(rooms, payment, notification);

            // Book 3 nights at £80 per night
            Booking booking = hotel.BookRoom(
                "Alice Smith",
                "alice@example.com",
                101,
                new DateTime(2025, 5, 10),
                new DateTime(2025, 5, 13),
                80,
                "4111111111111111");

            // Print the results
            Console.WriteLine("Booking created:");
            Console.WriteLine(booking);
            Console.WriteLine();
            Console.WriteLine($"Payment charged: {payment.WasCharged}");
            Console.WriteLine($"Amount charged: £{payment.LastAmount:F2}");
        }
    }
}