using System.Text.Json.Serialization;

namespace Arkitektur.WebUI.DTOs.CategoryDtos
{
    public class ResultCategoryDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("categoryName")]
        public string CategoryName { get; set; }
    }
}
