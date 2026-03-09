using System.ComponentModel.DataAnnotations;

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
        [StringLength(50)] //max length of the text
        [Required(ErrorMessage = "O nome da categoria é obrigatório")] // error message
        [Display(Name = "Nome da Categoria")] // name to show on screen
        public string Name { get; set; } = "";

        /* ************************************************************************** 
         * Relationships
         */

        /// <summary>
        /// List of photos that a category  has
        /// </summary>
        public ICollection<Photography> ListOfPhotos { get; set; } = [];

        /* ************************************************************************** 
         * Relationships M-N
         */
        public ICollection<Purchase> ListOfPurchases { get; set; }
    }
}
