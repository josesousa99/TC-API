using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace API.Models
{
    /// <summary>
    /// Photos Data
    /// </summary>
    public class Photography
    {
        /// <summary>
        /// PK
        /// </summary>
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Name of the photo
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// Some description of the photo
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// name of the file that we use to store the photo's file in disk
        /// </summary>
        public string File {  get; set; }
        /// <summary>
        /// Date of the photo
        /// </summary>
        public DateTime Date {  get; set; }
        /// <summary>
        /// The price a user must pay to purchse the photo
        /// </summary>
        public decimal Price { get; set; }

        /* ************************************************************************** 
         * Relationships
         */
        /// <summary>
        /// FK to Category of Photo
        /// </summary>
        [ForeignKey(nameof(Category))]
        public int CategoryFK { get; set; }
        /// <summary>
        /// FK to Category of Photo
        /// </summary>
        public Category Category { get; set; } 
    }
}
