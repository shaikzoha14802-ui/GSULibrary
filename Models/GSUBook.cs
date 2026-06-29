using System.ComponentModel.DataAnnotations;

namespace GSULibrary.Models
{
    public class GSUBook
    {
        [Key]
        public int GSUBookId { get; set; } 

        [Required(ErrorMessage = "Book Name is required.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required.")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Number of copies is required.")]
        public int NumberOfCopy { get; set; }
    }
}