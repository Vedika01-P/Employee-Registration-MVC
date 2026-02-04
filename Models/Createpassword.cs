using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DemoTasks.Models
{
    public class Createpassword
    {
        [Key]
        public int EmpId {  get; set; }

        [DataType(DataType.Password)]
        [StringLength(100)]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$",
        ErrorMessage = "Password must contain uppercase, lowercase, number and special character"
    )]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}