using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OrderService> _logger;

        public OrderService(ApplicationDbContext context, ILogger<OrderService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Manager)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Client)
                .Include(o => o.Manager)
                .Include(o => o.OrderMaterials)
                    .ThenInclude(om => om.MaterialVariant)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        public async Task<Order> CreateAsync(Order order)
        {
            order.OrderDate = DateTime.UtcNow;
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Заказ создан: ID={OrderId}", order.OrderId);
            return order;
        }

        public async Task<Order> UpdateAsync(Order order)
        {
            var existing = await _context.Orders.FindAsync(order.OrderId);
            if (existing == null)
                throw new KeyNotFoundException($"Заказ с ID {order.OrderId} не найден");

            existing.ClientId = order.ClientId;
            existing.ManagerId = order.ManagerId;
            existing.Status = order.Status;
            existing.TotalAmount = order.TotalAmount;
            existing.Notes = order.Notes;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Заказ обновлён: ID={OrderId}", order.OrderId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Заказ с ID {id} не найден");

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Заказ удалён: ID={OrderId}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Orders.AnyAsync(o => o.OrderId == id);
        }

        public async Task<OrderMaterial> AddMaterialAsync(int orderId, int materialVariantId, int quantity, string? note)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
                throw new KeyNotFoundException($"Заказ с ID {orderId} не найден");

            var variant = await _context.MaterialVariants.FindAsync(materialVariantId);
            if (variant == null)
                throw new KeyNotFoundException($"Материал с ID {materialVariantId} не найден");

            var orderMaterial = new OrderMaterial
            {
                OrderId = orderId,
                MaterialVariantId = materialVariantId,
                Quantity = quantity,
                Note = note
            };

            _context.OrderMaterials.Add(orderMaterial);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Материал добавлен в заказ: OrderId={OrderId}, Material={MaterialVariantId}, Qty={Quantity}",
                orderId, materialVariantId, quantity);

            return orderMaterial;
        }

        public async Task RemoveMaterialAsync(int orderMaterialId)
        {
            var orderMaterial = await _context.OrderMaterials.FindAsync(orderMaterialId);
            if (orderMaterial == null)
                throw new KeyNotFoundException($"Запись материала с ID {orderMaterialId} не найдена");

            _context.OrderMaterials.Remove(orderMaterial);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Материал удалён из заказа: OrderMaterialId={OrderMaterialId}", orderMaterialId);
        }

        public async Task<IEnumerable<OrderMaterial>> GetOrderMaterialsAsync(int orderId)
        {
            return await _context.OrderMaterials
                .Include(om => om.MaterialVariant)
                .ThenInclude(mv => mv.MaterialType)
                .Where(om => om.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<int> GetOrderIdByOrderMaterialIdAsync(int orderMaterialId)
        {
            var orderMaterial = await _context.OrderMaterials
                .Where(om => om.OrderMaterialId == orderMaterialId)
                .Select(om => new { om.OrderMaterialId, om.OrderId })
                .FirstOrDefaultAsync();
            if (orderMaterial == null)
                throw new KeyNotFoundException($"Запись материала с ID {orderMaterialId} не найдена");
            return orderMaterial.OrderId;
        }
    }
}