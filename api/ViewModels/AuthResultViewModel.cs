using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace Desktop.boredom.api.ViewModels
{
    public class AuthResultViewModel
    {
        [JsonPropertyName("token")]
        public string Token { get; set; } = string.Empty;

        [JsonProperty("result")]
        public ResultModel Result { get; set; } = new ResultModel();
    }
}