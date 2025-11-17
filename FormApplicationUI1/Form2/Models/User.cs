using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.ComponentModel;
namespace Form2.Models
{
    public class User
    {
        [Key]
        public int SId { get; set; }
        [Required]
        [Display(Name ="User Name")]
        public String Name { get; set; }
        [Required]
        [EmailAddress]
        public String Email { get; set; }
        public String Gender { get; set; }
        [Required]
        public String Course { get; set; }
        [Required]
        [PasswordPropertyText]
        public String Password {  get; set; }
        //[Timestamp]
        //public String Timings { get; set; }
    }
}