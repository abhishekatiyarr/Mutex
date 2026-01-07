using System.ComponentModel.DataAnnotations;

namespace Mutex.Models
{
    public class admin
    {
        [Key]
        public int AdminId { get; set; }

        public string UserEmail { get; set; }

        public string Password { get; set; }
    }
}
