//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using DataBaseLayer.Models;

//namespace ImplementationLayer.Interfaces
//{
//    public interface ISalesOrderRepository : IRepository<SalesOrder>
//    {
//        Task<SalesOrder> GetOrderWithDetailsAsync(int orderId);
//        Task<List<SalesOrder>> GetCustomerOrdersAsync(int customerId);
//        Task<List<SalesOrder>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
//        Task<List<SalesOrder>> GetOrdersByStatusAsync(string status);
//    }
//}