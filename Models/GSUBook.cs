using System.ComponentModel.DataAnnotations;

namespace GSULibrary.Models
{
    public class GSUBook
    {
        [Key]
        public int GSUBookId { get; set; }

        [Required(ErrorMessage = "Please enter a name.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter an author.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter an ISBN.")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a price.")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage = "Please enter number of copies.")]
        [Range(1, 5, ErrorMessage = "The field NumberOfCopy must be between 1 and 5.")]
        public int? NumberOfCopy { get; set; }
    }
}
