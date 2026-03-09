namespace API.Models
{
    /// <summary>
    /// Web Shop user's data
    /// </summary>
    public class MyUser
    {
        /// <summary>
        /// PK
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// name of user
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// address of user
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// postal code of user
        /// </summary>
        public string PostalCode { get; set; }
        /// <summary>
        /// Country of user
        /// </summary>
        public string Country { get; set; }
        /// <summary>
        /// Tax number of user
        /// </summary>
        public string TaxNumber { get; set; }
        /// <summary>
        /// Cellphone number of user
        /// </summary>
        public string CellPhone { get; set; }

        /* ************************************************************************** 
         * Relationships
         */

        /// <summary>
        /// List of purchases a user makes
        /// </summary>
        public ICollection<Purchase>ListOfPurchases { get; set; }
    }
}
