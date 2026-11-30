using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<Order> CreateAsync(Order order);
        Task<Order> UpdateAsync(Order order);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        Task<OrderMaterial> AddMaterialAsync(int orderId, int materialVariantId, int quantity, string? note);
        Task RemoveMaterialAsync(int orderMaterialId);
        Task<IEnumerable<OrderMaterial>> GetOrderMaterialsAsync(int orderId);
        Task<int> GetOrderIdByOrderMaterialIdAsync(int orderMaterialId);
    }
}