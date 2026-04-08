using ContactManagement.API.Models;

namespace ContactManagement.API.DataAccess
{
    public interface IContactRepository
    {
        List<ContactInfo> GetAll();
        ContactInfo GetById(int id);
        ContactInfo Create(ContactInfo contact);
        bool Update(int id, ContactInfo contact);
        bool Delete(int id);
    }
}