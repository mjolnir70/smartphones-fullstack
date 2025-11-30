using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Radhesh.Phone.API.Models
{
    public class Manufacturer
    {
        [Key]
        public int Id { get; set; }

        [StringLength(40)]
        [Required]
        public string Name { get; set; }

        // Navigational property
        [JsonIgnore]
        public ICollection<Smartphone> Smartphones { get; set; } = new List<Smartphone>();
    }
}
