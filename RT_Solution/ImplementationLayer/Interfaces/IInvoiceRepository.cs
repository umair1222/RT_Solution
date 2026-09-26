//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using DataBaseLayer.Models;

//namespace ImplementationLayer.Interfaces
//{
//    public interface IInvoiceRepository : IRepository<Invoice>
//    {
//        Task<Invoice> GetInvoiceWithDetailsAsync(int invoiceId);
//        Task<List<Invoice>> GetInvoicesByCustomerAsync(int customerId);
//        Task<List<Invoice>> GetInvoicesByDateRangeAsync(DateTime startDate, DateTime endDate);
//        Task<List<Invoice>> GetPendingInvoicesAsync();
//    }
//}