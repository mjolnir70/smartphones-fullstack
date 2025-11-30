using Radhesh.Phone.API.Models;

namespace Radhesh.Phone.API.Repository
{
    public interface ISmartPhoneSpecRepository
    {
        public List<SmartPhoneSpec> GetSpecifications();
        public SmartPhoneSpec GetSpecification(int id);
        public void AddSpecification(SmartPhoneSpec spec);
        public bool UpdateSpecification(int id, SmartPhoneSpec spec);
        public bool DeleteSpecification(int id);
    }
}
