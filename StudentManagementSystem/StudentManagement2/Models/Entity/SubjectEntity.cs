using System.ComponentModel.DataAnnotations;

namespace StudentManagement2.Models.Entity
{

    public class SubjectEntity
    {
        [Key]
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectDescription { get; set; }
        public int SubjectCredit { get; set; }

        //many-many mapping : join table
        public ICollection<StudentEntity> Students { get; set; } = new List<StudentEntity>();
    }
}
