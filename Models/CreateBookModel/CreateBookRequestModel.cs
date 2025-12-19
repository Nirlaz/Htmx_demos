using System.ComponentModel.DataAnnotations;

namespace Models.CreateBookModel
{
    public class CreateBookRequestModel
    {
        [Required]
        public string BookName { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }
    }
}
