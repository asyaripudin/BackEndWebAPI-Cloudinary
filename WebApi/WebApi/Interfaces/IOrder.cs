using WebApi.DTO;
using WebApi.Models;
namespace WebApi.Interfaces
{
    public interface IOrder
    {
        Task<IEnumerable<OrderResponse>> GetOrder();
        Task<Order>GetOrderByOrderId(int orderId);
        Task<int> GetOrderId();
        Task<string> InvoiceNumber();
        Task<Order> UpdateOrder(UpdateOrderRequest request);
        Task<OrderResponse> CreateOrder(Order order);
        Task<bool> DeleteOrder(int orderId);

    }
}
