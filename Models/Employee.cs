using System.ComponentModel.DataAnnotations;

namespace CrudApplication123.Models
{
    public class Employee
    {
        [Key]
        [Display(Name = "Employee ID")]
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(50)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Department { get; set; }

        [Range(5000,50000)]
        public decimal Salary { get; set; }

        [DataType(DataType.Date)]
        public DateTime JoiningDate { get; set; }
    }
}
