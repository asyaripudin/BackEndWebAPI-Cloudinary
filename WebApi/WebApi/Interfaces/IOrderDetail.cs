using WebApi.DTO;
using WebApi.Models;
namespace WebApi.Interfaces
{
    public interface IOrderDetail
    {
        Task<IEnumerable<OrderDetail>> GetOrderDetail();
        Task<int> GetOrderDetailId();
        Task<OrderDetail> GetOrderDetailByOrderDetailId(int OrderDetailId);
        Task<OrderDetail> UpdateOrderDetail(UpdateOrderDetailRequest request);
        Task<List<OrderDetail>> CreateOrderDetail(OrderDetail[] orderDetail);
        Task<bool> DeleteOrderDetail(int OrderDetailId);
    }
}
