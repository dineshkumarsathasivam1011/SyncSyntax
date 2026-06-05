using System.ComponentModel.DataAnnotations;

namespace SyncSyntax.Models
{
    public class Comments
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The  User Name is required")]
        [MaxLength(100, ErrorMessage = "The User Name cannot exceed 100 characters")]

        public string Username { get; set; }
        [DataType(DataType.Date)]
        public DateTime CommentDate { get; set; }
        [Required]
        public string Content { get; set; }
    }
}
