using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")]
        public int PersonId { get; set; }
        [Required]
        public int PassportNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        
        public DateOnly ExpiryDate {  get; set; }
        public Person Person { get; set; }
    }
}
