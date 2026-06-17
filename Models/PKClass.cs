using System.ComponentModel.DataAnnotations;

namespace PKCatalog.Models
{
    public class PKClass
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Number { get; set; } = "";

        [Required]
        public string Department { get; set; } = "";

        [Required]
        public int Credit { get; set; }

        [Required]
        public int Capacity { get; set; }
    }
}




