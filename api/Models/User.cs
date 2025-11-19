using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Desktop.boredom.api.Models
{
    public class User
    {
        [Key]
        [Column]
        public int Id { get; set; }
        [Column("username")]
        public string? Username { get; set; }
        [Column("password")]
        public string? Password { get; set; }
        [Column("email")]
        public string? Email { get; set; }
        [Column("verification_token")]
        public string? VerificationToken { get; set; }
        [Column("email_confirmed")]
        public bool EmailConfirmed { get; set; } = false;
        [Column("packet_id")]
        public int PacketId {get;set;} 
        public virtual List<Folder>? Folders {get;set;} = new List<Folder>();
    }
}