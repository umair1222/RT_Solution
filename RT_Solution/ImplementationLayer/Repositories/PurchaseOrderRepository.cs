using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DataBaseLayer.Models;
using ImplementationLayer.Interfaces;

namespace ImplementationLayer.Repositories
{
    public class PurchaseOrderRepository : Repository<PurchaseOrder>, IPurchaseOrderRepository
    {
        public PurchaseOrderRepository(RetailDbContext context) : base(context) { }

        public async Task<PurchaseOrder> GetOrderWithDetailsAsync(int orderId)
        {
            return await _context.PurchaseOrders
                .Include(po => po.PurchaseOrderDetails)
                .ThenInclude(pod => pod.Product)
                .Include(po => po.Supplier)
                .Include(po => po.Location)
                .FirstOrDefaultAsync(po => po.PurchaseOrderId == orderId);
        }

        public async Task<List<PurchaseOrder>> GetOrdersBySupplierAsync(int supplierId)
        {
            return await _context.PurchaseOrders
                .Where(po => po.SupplierId == supplierId)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }

        public async Task<List<PurchaseOrder>> GetPendingOrdersAsync()
        {
            return await _context.PurchaseOrders
                .Where(po => po.Postatus == "Draft" || po.Postatus == "Submitted")
                .Include(po => po.Supplier)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }

        public async Task<List<PurchaseOrder>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.PurchaseOrders
                .Where(po => po.OrderDate >= startDate && po.OrderDate <= endDate)
                .Include(po => po.Supplier)
                .OrderByDescending(po => po.OrderDate)
                .ToListAsync();
        }
    }
}