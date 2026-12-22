using System.ComponentModel.DataAnnotations;

namespace MercPass.Models
{
    //This models is for managers login
    public class Manager
    {
        public string managersName { get; set; }
        public string Surname { get; set; }
        [Key]
        public int EmployeeNumber { get; set; }
        public string Role { get; set; }
    }
}
