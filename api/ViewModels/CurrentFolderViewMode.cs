using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Desktop.boredom.api.ViewModels
{
    public class CurrentFolderViewModel
    {
        [JsonProperty("guid")]
        public Guid Guid { get; set; }
        [JsonProperty("userId")]
        public int UserId { get; set; }
        [JsonProperty("page")]
        public int Page {get;set;}
    }
}