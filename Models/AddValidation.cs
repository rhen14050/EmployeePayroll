using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace EmployeePayroll.Models
{
    public class AddEmployeeViewModel
    {
        [Required(ErrorMessage = "Last name is required")]
        public string last_name { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name is required")]
        public string first_name { get; set; } = string.Empty;

        public string middle_name { get; set; } = string.Empty; // optional

        [Required(ErrorMessage = "Birthday is required")]
        [DataType(DataType.Date)]
        public DateTime birthday { get; set; }

        [Required(ErrorMessage = "Daily rate is required")]
        [Range(0, double.MaxValue, ErrorMessage = "Daily rate must be positive")]
        public decimal daily_rate { get; set; }

        [Required]
        [RegularExpression("^(?i)(MWF|TTHS)$", ErrorMessage = "Working Days must be MWF or TTHS")]
        public string working_days { get; set; } = "";


        
    }


}