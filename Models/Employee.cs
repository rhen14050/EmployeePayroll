using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeePayroll.Models
{
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        [Required]
        [StringLength(20)]
        public required string EmployeeNumber { get; set; } 

        [Required]
        [StringLength(50)]
        public required string LastName { get; set; }

        [Required]
        [StringLength(50)]
        public required string FirstName { get; set; }
        
        [Required]
        [StringLength(50)]      
        public string? MiddleName { get; set; } // this set to nullable or optional
        [Required]
        public DateOnly  Birthday { get; set; }  

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DailyRate { get; set; }

        [Required]
        public int LogDel { get; set; } = 0;

        [Required]
        [StringLength(4)]
        public required string WorkingDays { get; set; } // "MWF" or "TTHS"
    }
}
