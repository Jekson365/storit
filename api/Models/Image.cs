using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Desktop.boredom.api.Models
{
    public class Image
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        [Column("folder_id")]
        public int FolderId { get; set; }
        [Column("path")]
        public string Path { get; set; } = String.Empty;
        [Column("size")]
        public double Size {get;set;}
        [Column("resolution")]
        public string Resolution {get;set;} = String.Empty;
        [Column("created_at")]
        public DateTime CreatedAt { get; set;}  
        [ForeignKey(nameof(FolderId))]
        [System.Text.Json.Serialization.JsonIgnore]   
        public Folder Folder { get; set; }
    }
}