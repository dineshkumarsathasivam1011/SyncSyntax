using System.ComponentModel.DataAnnotations;

namespace SyncSyntax.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The  Category Name is required")]
        [MaxLength(200, ErrorMessage = "The Category Name cannot exceed 200 characters")]
        public string Name { get; set; }
        
        public string Description { get; set; } = string.Empty;
    }
}
