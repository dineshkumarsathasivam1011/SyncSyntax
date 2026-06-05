using System.ComponentModel.DataAnnotations;

namespace SyncSyntax.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The Title is required")]
        [MaxLength(400, ErrorMessage = "The Title cannot exceed 400 characters")]
        public string Title { get; set; }

        [Required(ErrorMessage = "The Content is required")]
        public string Content { get; set; }

        [Required(ErrorMessage = "The Author is required")]
        [MaxLength(100, ErrorMessage = "The Author cannot exceed 100 characters")]
        public string Author { get; set; }
        public string FeaturedImageUrl { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; } = DateTime.Now;

    }
}
