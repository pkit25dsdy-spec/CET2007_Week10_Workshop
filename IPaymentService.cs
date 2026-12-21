using System;
using System.Collections.Generic;
using System.Text;

namespace CET2007_Week10_Workshop
{
    // <summary>Takes payments.</summary>
    public interface IPaymentService
    {
        /// <summary>Charges the card with the given amount.</summary>
        void Charge(string cardNumber, double amount);
    }
}
