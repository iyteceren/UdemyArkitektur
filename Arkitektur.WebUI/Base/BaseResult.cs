using System.Text.Json.Serialization;

namespace Arkitektur.WebUI.Base
{
    public class BaseResult<T>
    {
        [JsonPropertyName("data")]
        public T? Data { get; set; }

        [JsonPropertyName("errors")]
        public List<Error> Errors { get; set; }

        [JsonPropertyName("isSuccessful")]
        public bool IsSuccessful { get; set; }

        [JsonIgnore]
        public bool IsFailure => !IsSuccessful;
    }
    public class Error
    {
        public string PropertyName { get; set; }
        public string ErrorMessage { get; set; }
    }
}
