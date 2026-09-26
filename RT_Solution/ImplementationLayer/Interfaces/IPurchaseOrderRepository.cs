using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IPurchaseOrderRepository : IRepository<PurchaseOrder>
    {
        Task<PurchaseOrder> GetOrderWithDetailsAsync(int orderId);
        Task<List<PurchaseOrder>> GetOrdersBySupplierAsync(int supplierId);
        Task<List<PurchaseOrder>> GetPendingOrdersAsync();
        Task<List<PurchaseOrder>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}