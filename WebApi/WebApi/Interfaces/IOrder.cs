using WebApi.DTO;
using WebApi.Models;
namespace WebApi.Interfaces
{
    public interface IOrder
    {
        Task<IEnumerable<Order>> GetOrder();
        Task<Order>GetOrderByOrderId(int orderId);
        Task<int> GetOrderId();
        Task<Order> UpdateOrder(UpdateOrderRequest request);
        Task<Order> CreateOrder(Order order);
        Task<bool> DeleteOrder(int orderId);

    }
}
