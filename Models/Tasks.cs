using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_PRO.Models
{
    public class Tasks
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        [JsonIgnore]
        public string UserId { get; set; } = string.Empty;
        [JsonIgnore]
        public ApplicationUser? User { get; set; }

    }
}
