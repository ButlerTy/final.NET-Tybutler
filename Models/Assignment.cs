using System.ComponentModel.DataAnnotations;

namespace final.Models
{
    public class Assignment
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public int? Grade { get; set; }
    }
}
