using Microsoft.EntityFrameworkCore;
using Radhesh.Phone.API.Database;
using Radhesh.Phone.API.DTO;
using Radhesh.Phone.API.Models;

namespace Radhesh.Phone.API.Repository
{
    public class SmartphoneRepository : ISmartphoneRepository
    {
        PhoneDbContext phoneDbContext;

        public SmartphoneRepository(PhoneDbContext phoneDbContext)
        {
            this.phoneDbContext = phoneDbContext;
        }

        public void AddSmartPhone(Smartphone phone)
        {
            phoneDbContext.Smartphones.Add(phone);
            phoneDbContext.SaveChanges();
        }

        public bool DeleteSmartphone(int id)
        {
            Smartphone smartphone = GetSmartphone(id);
            if (smartphone != null)
            {
                phoneDbContext.Smartphones.Remove(smartphone);
                phoneDbContext.SaveChanges();
                return true;
            }
            return false;
        }

        public List<Smartphone> GetAllSmartphones()
        {
            return phoneDbContext.Smartphones.Include(s => s.SmartPhoneSpec).Include(m => m.Manufacturer).ToList();
        }

        public Smartphone GetSmartphone(int id)
        {
            Smartphone existingPhone = phoneDbContext.Smartphones.FirstOrDefault(s => s.Id == id);
            if (existingPhone != null)
            {
                // Lazy loading
                existingPhone.Manufacturer = phoneDbContext.Manufacturers.FirstOrDefault(m => m.Id == existingPhone.ManufacturerId);
                existingPhone.SmartPhoneSpec = phoneDbContext.Specs.FirstOrDefault(s => s.Id == existingPhone.SpecId);
            }
            return existingPhone;
        }

        public bool UpdateSmartphone(int id, Smartphone phone)
        {
            Smartphone existingPhone = GetSmartphone(id);
            if (existingPhone != null)
            {
                // update only those fields which are passed in the body
                existingPhone.Name = phone.Name == null ? existingPhone.Name : phone.Name;
                existingPhone.Price = phone.Price == 0 ? existingPhone.Price : phone.Price;
                existingPhone.ManufacturerId = phone.ManufacturerId == 0 ? existingPhone.ManufacturerId : phone.ManufacturerId;
                existingPhone.SpecId = phone.SpecId == 0 ? existingPhone.SpecId : phone.SpecId;

                phoneDbContext.SaveChanges();
                return true;
            }
            return false;
        }

        public List<Smartphone> Search(SearchDTO searchBody)
        {
            IQueryable<Smartphone> queryResult = phoneDbContext.Smartphones.Include(s => s.SmartPhoneSpec).Include(m => m.Manufacturer);
            
            if (!string.IsNullOrEmpty(searchBody.ManufacturerName))
                queryResult = queryResult.Where(p => p.Manufacturer.Name == searchBody.ManufacturerName);

            if (!string.IsNullOrEmpty(searchBody.Processor))
                queryResult = queryResult.Where(p => p.SmartPhoneSpec.Processor == searchBody.Processor);

            if (searchBody.Storage != null)
                queryResult = queryResult.Where(p => p.SmartPhoneSpec.Storage == searchBody.Storage);

            if (searchBody.Ram != null)
                queryResult = queryResult.Where(p => p.SmartPhoneSpec.Ram == searchBody.Ram);

            var result = queryResult.ToList();

            return result;
        }
    }
}
