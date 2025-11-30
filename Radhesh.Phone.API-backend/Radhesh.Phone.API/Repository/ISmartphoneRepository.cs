using Radhesh.Phone.API.DTO;
using Radhesh.Phone.API.Models;

namespace Radhesh.Phone.API.Repository
{
    public interface ISmartphoneRepository
    {
        public List<Smartphone> GetAllSmartphones();
        public Smartphone GetSmartphone(int id);
        public void AddSmartPhone(Smartphone phone);
        public bool UpdateSmartphone(int id, Smartphone phone);
        public bool DeleteSmartphone(int id);
        public List<Smartphone> Search(SearchDTO searchBody);

    }
}
