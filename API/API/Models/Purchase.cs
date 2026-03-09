using Mono.TextTemplating;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Date of the purchase
        /// </summary>
        public DateTime Date { get; set; }
        /// <summary>
        /// State of the purchase
        /// </summary>
        public State State { get; set; }

        /* ************************************************************************** 
         * Relationships 1-N
         */

        /// <summary>
        /// FK to the buyer
        /// </summary>
        [ForeignKey(nameof(Buyer))]
        public int BuyerFK { get; set; }
        public MyUser Buyer { get; set; }

        /* ************************************************************************** 
         * Relationships M-N
         */
        public ICollection<Photography> ListOfPhotos { get; set; }
    }

    /// <summary>
    /// Available states related with a purchase
    /// </summary>
    public enum State
    {
        Pending, Paid, Sent, Delivered, Closed
    }
}
