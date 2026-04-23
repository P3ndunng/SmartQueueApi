using System.ComponentModel.DataAnnotations.Schema;

namespace SmartQueue.Models
{
    [Table("Users")]

    public class User
    {
        public int UserID { get; set; }
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
    }
}
