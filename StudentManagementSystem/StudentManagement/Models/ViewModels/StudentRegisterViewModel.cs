using Microsoft.AspNetCore.Mvc.Rendering;
using StudentManagement.Models.Entity;

namespace StudentManagement.Models.ViewModels
{
    public class StudentRegisterViewModel
    {
        
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string StudentPhone { get; set; }
        // Dropdown list : text , value,select
        public IEnumerable<SelectListItem> Subjects { get; set; }
        // Selected subject ID (binds dropdown)
        public int SubjectId { get; set; }
        public string SPwd { get; set; }

    }
}
