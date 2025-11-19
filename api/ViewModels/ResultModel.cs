using Newtonsoft.Json;


namespace Desktop.boredom.api.ViewModels
{
    public class ResultModel
    {
        [JsonProperty("status")]
        public int Status { get; set; } = 0;
        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;
        [JsonProperty("data")]
        public object Data { get; set; } = new object();
    }
}