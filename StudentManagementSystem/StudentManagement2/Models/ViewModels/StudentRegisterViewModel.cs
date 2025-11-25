using Microsoft.AspNetCore.Mvc.Rendering;
using StudentManagement2.Models.Entity;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement2.Models.ViewModels
{
    public class StudentRegisterViewModel
    {
        [Required(ErrorMessage = "Student name is required")]
        [StringLength(50)]
        public string StudentName { get; set; }
        [Required]
        [EmailAddress]
        public string StudentEmail { get; set; }
        [Required]
        [Phone]
        public string StudentPhone { get; set; }
        // Dropdown list : text , value,select

        public IEnumerable<SelectListItem> Subjects { get; set; }
        // Selected subject ID (binds dropdown)
        [Required(ErrorMessage = "Please select a subject")]
        // multiple selected subject IDs
        public List<int> SubjectIds { get; set; } = new List<int>();

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string SPwd { get; set; }

    }
}
