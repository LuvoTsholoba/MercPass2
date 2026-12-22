using System.ComponentModel.DataAnnotations;

namespace MercPass.Models
{
    //This is the passout for the Merchandiser
    public class PassOut
    {
        public string managersName { get; set; } = "";
        public string Name { get; set; } = "";
        [Required(ErrorMessage = " Please enter the company's name")]
        public string CompanyName { get; set; } = "";
        public int UserId { get; set; }
        [Key]
        //(ErrorMessage = "Please enter your Employee Number")
        public int EmployeeId  { get; set; }
        [Required]
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        [Required]
        public TimeOnly ClockedIn { get; set; }
        [Required(ErrorMessage = " Please enter the reason")]
        public string Reason { get; set; } = "";
        public string? Status { get; set; } = "Pending";
        public int ManagersId { get; set; }
        public TimeOnly ManagersTime { get; set; }
        public DateOnly ManagersDate { get; set; }
    }
}
