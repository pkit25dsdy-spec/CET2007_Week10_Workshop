using System;
using System.Collections.Generic;
using System.Text;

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
}
