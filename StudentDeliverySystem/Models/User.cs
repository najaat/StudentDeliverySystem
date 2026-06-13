using System.ComponentModel.DataAnnotations;
namespace StudentDeliverySystem.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "You Must Enter Your Name")]
        public string Username { get; set; }
        [Required(ErrorMessage = "You Must Enter Your Password")]
        public string Password { get; set; }
        public ICollection<DeliveryRequest>? DeliveryRequests { get; set; }
    }
}