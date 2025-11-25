using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StudentManagement2.Models.Entity
{
    [Table("Stbl")]
    public class StudentEntity
    {
        [Key]
        public int SId { get; set; }
        [Required]
        [Column("Student Name")]
        public string SName { get; set; }
        [Required]
        [Column("Student Phone")]
        public string SPhone { get; set; }
        [Required]
        [Column("Student Email")]
        public string SEmail { get; set; }
        
        //many-many mapping : join table
        public ICollection<SubjectEntity> SSubjects { get; set; } = new List<SubjectEntity>();
        [Required]
        [Column("Student Password")]
        public string SPwd { get; set; }

    }
}
