using Mono.TextTemplating;

namespace API.Models
{
    /// <summary>
    /// data related with the Photos that a user purchases
    /// </summary>
    public class Purchase
    {
        /// <summary>
        /// PK
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Date of the purchase
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// State of the purchase
        /// </summary>
        public State State { get; set; }
    }

    /// <summary>
    /// Available states related with a purchase
    /// </summary>
    public enum State
    {
        Pending, Paid, Sent, Delivered, Closed
    }
}
