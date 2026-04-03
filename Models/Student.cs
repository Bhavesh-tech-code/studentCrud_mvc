using System.ComponentModel.DataAnnotations;

namespace studentCrud_mvc.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public int Age { get; set; }

        [EmailAddress]
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public bool IsActive { get; set; }
    }
}