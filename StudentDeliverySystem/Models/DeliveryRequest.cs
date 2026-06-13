using StudentDeliverySystem.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace StudentDeliverySystem.Models
{
    public class DeliveryRequest
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "You Must Enter the Store Name")]
        public string Storename { get; set; }
        [Required(ErrorMessage = "You Must Enter Your Phone")]
        [Phone]
        public string CustomerPhone { get; set; }
        [Required(ErrorMessage = "You Must Enter Your Address")]
        public string CustomerAddress { get; set; }
        [Required(ErrorMessage = "You Must Enter Your Order Details")]
        public string OrderDetails { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}