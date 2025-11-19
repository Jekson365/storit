using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Desktop.boredom.api.Models
{
    public class Folder
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        [Column("create_date")]
        public DateTime CreateDate { get; set; }
        [Column("guid")]
        public Guid Guid { get; set; } = Guid.NewGuid();
        [Column("user_id")]
        public int UserId { get; set; }
        public ICollection<Image>? Images { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual User? User {get;set;}
    }
}