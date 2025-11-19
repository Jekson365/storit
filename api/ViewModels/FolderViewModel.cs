using System.Text.Json.Serialization;
using Desktop.boredom.api.Models;
using Newtonsoft.Json;

namespace Desktop.boredom.api.ViewModels
{
    public class FolderViewModel
    {
        [JsonProperty("id")]
        public int Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; }
        [JsonProperty("guid")]
        public Guid Guid { get; set; } = Guid.NewGuid();
        [JsonProperty("user_id")]
        public int UserId { get; set; }
        [JsonProperty("folder_size")]
        public double FolderSize { get; set; }
        public ICollection<Image>? Images { get; set; }
        [JsonProperty("count")]
        public int Count {get;set;}
    }
}