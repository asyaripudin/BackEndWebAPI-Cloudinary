using System.Collections;
using WebApi.DTO;
using WebApi.Models;
namespace WebApi.Interfaces
{
    public interface ICustomer
    {
        Task<IEnumerable<Customer>> GetAllCustomer();
        Task<Customer?> GetCustomerByCustomerID(string CustomerID);
       
        Task<Customer> CreateCustomer(Customer customer);

        Task<Customer> UpdateCustomer(UpdateCustomerRequest request);
        Task <string> GetCustomerID();
        Task<bool> DeleteCustomer(string CustomerID);
        
    }
}
