using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace DemoTasks.Models
{
    public class EmpRegistration
    {
        [Key]
        public int EmpId {  get; set; }

        [Required]
        [StringLength(100)]
        public string Fullname { get; set; }

        [Required ,EmailAddress,StringLength(100)]
        public string Email { get; set; }

        [StringLength(15)]
        public string MobileNo {  get; set; }

        [StringLength (10)]
        public string Gender {  get; set; }

        [StringLength(200)]
        public string EmpAddress { get; set; }
        public string Password { get; set; }
        public bool IsPasswordSet { get; set; }

        public string ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }



    }
}