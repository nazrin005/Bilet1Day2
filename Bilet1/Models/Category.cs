using Bilet1.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Bilet1.Models
{
    public class Category:BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        [
           StringLength(10, ErrorMessage = "Name cannot be longer than 10 chracters."),
           MinLength(2, ErrorMessage = "Name must be at least 2 chracters long. ")
       ]
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
