using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Radhesh.Phone.API.Models
{
    public class SmartPhoneSpec
    {
        [Key]
        public int Id { get; set; }

        [StringLength(40)]
        public string? Processor { get; set; }

        [Range(0,16)]
        public int Ram { get; set; }

        [Range(0, 256)]
        public int Storage { get; set; }

        [JsonIgnore]
        public ICollection<Smartphone> Smartphones { get; set; } = new List<Smartphone>();
    }
}
