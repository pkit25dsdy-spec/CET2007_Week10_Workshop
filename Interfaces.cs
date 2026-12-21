using System;

namespace CET2007_Week10_Workshop
{
    /// <summary>Checks and reserves hotel rooms.</summary>
    public interface IRoomAvailabilityService
    {
        /// <summary>Returns true if the room is free for the dates.</summary>
        bool IsRoomAvailable(int roomNumber, DateTime checkIn, DateTime checkOut);

        /// <summary>Reserves the room for the dates.</summary>
        void ReserveRoom(int roomNumber, DateTime checkIn, DateTime checkOut);
    }

    /// <summary>Takes payments.</summary>
    public interface IPaymentService
    {
        /// <summary>Charges the card with the given amount.</summary>
        void Charge(string cardNumber, double amount);
    }

    /// <summary>Sends messages to guests.</summary>
    public interface INotificationService
    {
        /// <summary>Sends a booking confirmation to the email address.</summary>
        void SendBookingConfirmation(string email, Booking booking);
    }
}