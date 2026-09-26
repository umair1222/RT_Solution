//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using DataBaseLayer.Models;
//using ImplementationLayer.Interfaces;

//namespace ImplementationLayer.Repositories
//{
//    public class SalesOrderRepository : Repository<SalesOrder>, ISalesOrderRepository
//    {
//        public SalesOrderRepository(RetailDbContext context) : base(context) { }

//        public async Task<SalesOrder> GetOrderWithDetailsAsync(int orderId)
//        {
//            return await _context.SalesOrders
//                .Include(so => so.SalesOrderDetails)
//                .ThenInclude(sod => sod.Product)
//                .Include(so => so.Customer)
//                .Include(so => so.Location)
//                .FirstOrDefaultAsync(so => so.OrderId == orderId);

//        }

//        public async Task<List<SalesOrder>> GetCustomerOrdersAsync(int customerId)
//        {
//            return await _context.SalesOrders
//                .Where(so => so.CustomerId == customerId)
//                .OrderByDescending(so => so.OrderDate)
//                .ToListAsync();
//        }

//        public async Task<List<SalesOrder>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
//        {
//            return await _context.SalesOrders
//                .Where(so => so.OrderDate >= startDate && so.OrderDate <= endDate)
//                .OrderByDescending(so => so.OrderDate)
//                .ToListAsync();
//        }

//        public async Task<List<SalesOrder>> GetOrdersByStatusAsync(string status)
//        {
//            return await _context.SalesOrders
//                .Where(so => so.OrderStatus == status)
//                .Include(so => so.Customer)
//                .OrderByDescending(so => so.OrderDate)
//                .ToListAsync();
//        }
//    }
//}