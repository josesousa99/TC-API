namespace API.Models
{
    /// <summary>
    /// data reçated with a photo's category
    /// </summary>
    public class Category
    {
        /// <summary>
        /// PK
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Name of Category
        /// </summary>
        public string Category {  get; set; }

        /* ************************************************************************** 
         * Relationships
         */

        /// <summary>
        /// List of photos that a category  has
        /// </summary>
        public ICollection<Photography>ListOfPhotos { get; set; }

        /* ************************************************************************** 
         * Relationships M-N
         */
        public ICollection<Purchase> ListOfPurchases { get; set; }
    }
}
