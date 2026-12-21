using System;

namespace CET2007_Week10_Workshop
{
    /// <summary>Coordinates the booking workflow.</summary>
    public class HotelBookingService
    {
        private readonly IRoomAvailabilityService _roomAvailability;
        private readonly IPaymentService _paymentService;
        private readonly INotificationService _notificationService;

        /// <summary>Creates the service from its three dependencies.</summary>
        public HotelBookingService(IRoomAvailabilityService roomAvailability,
            IPaymentService paymentService, INotificationService notificationService)
        {
            _roomAvailability = roomAvailability ?? throw new ArgumentNullException(nameof(roomAvailability));
            _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        }

        /// <summary>Books a room, charges the guest and sends confirmation.</summary>
        public Booking BookRoom(string guestName, string guestEmail, int roomNumber,
            DateTime checkIn, DateTime checkOut, double pricePerNight, string cardNumber)
        {
            // i. validate every input
            if (string.IsNullOrWhiteSpace(guestName))
                throw new ArgumentException("Guest name is required.", nameof(guestName));
            if (string.IsNullOrWhiteSpace(guestEmail))
                throw new ArgumentException("Email is required.", nameof(guestEmail));
            if (roomNumber <= 0)
                throw new ArgumentOutOfRangeException(nameof(roomNumber));
            if (checkOut.Date <= checkIn.Date)
                throw new ArgumentOutOfRangeException(nameof(checkOut));
            if (pricePerNight <= 0)
                throw new ArgumentOutOfRangeException(nameof(pricePerNight));
            if (string.IsNullOrWhiteSpace(cardNumber))
                throw new ArgumentException("Card number is required.", nameof(cardNumber));

            // ii. check availability
            if (!_roomAvailability.IsRoomAvailable(roomNumber, checkIn, checkOut))
                throw new InvalidOperationException("Room is not available.");

            // iii. reserve the room
            _roomAvailability.ReserveRoom(roomNumber, checkIn, checkOut);

            // iv. work out nights and total
            int nights = (checkOut.Date - checkIn.Date).Days;
            double totalPrice = nights * pricePerNight;

            // v. charge the payment
            _paymentService.Charge(cardNumber, totalPrice);

            // vi. create, confirm and return the booking
            var booking = new Booking(guestName, roomNumber, checkIn, checkOut, totalPrice);
            _notificationService.SendBookingConfirmation(guestEmail, booking);
            return booking;
        }
    }
}