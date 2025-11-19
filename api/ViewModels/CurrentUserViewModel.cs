using Newtonsoft.Json;

namespace Desktop.boredom.api.ViewModels
{
    public class CurrentUserViewModel
    {
        [JsonProperty("email")]
        public string Email { get; set; } = string.Empty;
        [JsonProperty("Id")]
        public int Id {get;set;}
        [JsonProperty("username")]
        public string Username { get; set; } = string.Empty;
        [JsonProperty("email_confirmed")]
        public bool EmailConfirmed { get; set; }
        [JsonProperty("space")]
        public double Space { get; set; }
        [JsonProperty("max_space")]
        public double MaxSpace {get;set;}
    }
}