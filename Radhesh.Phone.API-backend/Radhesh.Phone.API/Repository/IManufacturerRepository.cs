using Radhesh.Phone.API.Models;

namespace Radhesh.Phone.API.Repository
{
    public interface IManufacturerRepository
    {
        public List<Manufacturer> GetManufacturers();
        public Manufacturer GetManufacturer(int id);
        public void AddManufacturer(Manufacturer manufacturer);
        public bool UpdateManufacturer(int id, Manufacturer manufacturer);
        public bool DeleteManufacturer(int id);
    }
}
