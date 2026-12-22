using System.ComponentModel.DataAnnotations;

namespace MercPass.Models
{
    //This Model is for Merchandiser
    public class Merchandiser
    {
        public string fullName { get;set;}
        public string surName { get; set; }
        [Key]
        public int EmployeeNumber { get; set; }
        public string Email { get; set; }
        public string CompanyName { get; set; }
        public string Role { get; set; }
        public string ManagerName { get; set; }
        public string ManagerSurname { get; set; }
        public int ManagerNumber { get; set; }
        
    }
}
