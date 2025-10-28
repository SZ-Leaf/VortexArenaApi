using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VortexArena.Api.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [Required, MaxLength(30)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(45)]
        public string Firstname { get; set; } = string.Empty;

        [Required, MaxLength(45)]
        public string Lastname { get; set; } = string.Empty;

        [Required, MaxLength(75)]
        public string Email { get; set; } = string.Empty;


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
