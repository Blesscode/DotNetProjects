using System.ComponentModel.DataAnnotations;

namespace _02_Get_With_EntityFramework.Models
{
    public class StudentEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int Age { get; set; }
        [Required]
        public string email { get; set; }
        [Required]
        public string Sex { get; set; }
        [Required]
        public string stream { get; set; }
    }
}
