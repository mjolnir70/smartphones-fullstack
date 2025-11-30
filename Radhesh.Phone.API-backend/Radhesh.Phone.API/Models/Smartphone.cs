 using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Radhesh.Phone.API.Models
{
    public class Smartphone
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }
        public double Price { get; set; }
        public int ManufacturerId { get; set; }
        public int SpecId { get; set; }

        [ForeignKey("ManufacturerId")]
        public Manufacturer? Manufacturer { get; set; }

        [ForeignKey("SpecId")]
        public SmartPhoneSpec? SmartPhoneSpec { get; set; }
    }
}
