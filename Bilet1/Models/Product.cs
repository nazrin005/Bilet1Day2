using Azure;
using Bilet1.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bilet1.Models
{
    public class Product:BaseEntity
    {

        [Required(ErrorMessage = "Name is required")]
        [
            StringLength(10, ErrorMessage = "Name cannot be longer than 10 chracters."),
            MinLength(2, ErrorMessage = "Name must be at least 2 chracters long. ")
        ]
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        public Category? Category { get; set; }
        public int? CategoryId { get; set; }
    }
}
