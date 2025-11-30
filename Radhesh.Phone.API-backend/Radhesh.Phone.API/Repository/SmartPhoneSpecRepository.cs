using Radhesh.Phone.API.Database;
using Radhesh.Phone.API.Models;

namespace Radhesh.Phone.API.Repository
{
    public class SmartPhoneSpecRepository : ISmartPhoneSpecRepository
    {
        PhoneDbContext phoneDbContext;

        public SmartPhoneSpecRepository(PhoneDbContext phoneDbContext)
        {
            this.phoneDbContext = phoneDbContext;
        }

        public void AddSpecification(SmartPhoneSpec spec)
        {
            phoneDbContext.Specs.Add(spec);
            phoneDbContext.SaveChanges();
        }

        public bool DeleteSpecification(int id)
        {
            var existingSpec = GetSpecification(id);
            if (existingSpec != null)
            {
                phoneDbContext.Specs.Remove(existingSpec);
                phoneDbContext.SaveChanges();
                return true;
            }
            return false;
        }

        public SmartPhoneSpec GetSpecification(int id)
        {
            var existingSpec = phoneDbContext.Specs.FirstOrDefault(s => s.Id == id);
            return existingSpec;
        }

        public List<SmartPhoneSpec> GetSpecifications()
        {
            return phoneDbContext.Specs.ToList();
        }

        public bool UpdateSpecification(int id, SmartPhoneSpec spec)
        {
            var existingSpec = GetSpecification(id);
            if (existingSpec != null)
            {
                existingSpec.Processor = spec.Processor == null ? existingSpec.Processor : spec.Processor;
                existingSpec.Ram = spec.Ram == 0 ? existingSpec.Ram : spec.Ram;
                existingSpec.Storage = spec.Storage == 0 ? existingSpec.Storage : spec.Storage;
                phoneDbContext.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
