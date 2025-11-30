using Radhesh.Phone.API.Database;
using Radhesh.Phone.API.Models;

namespace Radhesh.Phone.API.Repository
{
    public class ManufacturerRepository : IManufacturerRepository
    {
        PhoneDbContext phoneDbContext;

        public ManufacturerRepository(PhoneDbContext phoneDbContext)
        {
            this.phoneDbContext = phoneDbContext;
        }

        public void AddManufacturer(Manufacturer manufacturer)
        {
            phoneDbContext.Manufacturers.Add(manufacturer);
            phoneDbContext.SaveChanges();
        }

        public bool DeleteManufacturer(int id)
        {
            var existingManufacturer = GetManufacturer(id);
            if (existingManufacturer != null)
            {
                phoneDbContext.Manufacturers.Remove(existingManufacturer);
                phoneDbContext.SaveChanges();
                return true;
            }
            return false;
        }

        public Manufacturer GetManufacturer(int id)
        {
            var existingManufacturer = phoneDbContext.Manufacturers.FirstOrDefault(m => m.Id == id);
            return existingManufacturer;
        }

        public List<Manufacturer> GetManufacturers()
        {
            return phoneDbContext.Manufacturers.ToList();
        }

        public bool UpdateManufacturer(int id, Manufacturer manufacturer)
        {
            var existingManufacturer = GetManufacturer(id);
            if(existingManufacturer != null)
            {
                existingManufacturer.Name = manufacturer.Name;
                phoneDbContext.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
