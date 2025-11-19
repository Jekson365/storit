using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Desktop.boredom.api.ViewModels
{
    public class UserVerifyViewModel
    {
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonProperty("data")]
        public object? Data { get; set; } = new object();

        [JsonProperty("result")]
        public ResultModel Result { get; set; } = new ResultModel();
    }
}