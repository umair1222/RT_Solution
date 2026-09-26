using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataBaseLayer.Models;

namespace ImplementationLayer.Interfaces
{
    public interface IGoodsReceiptNoteRepository : IRepository<GoodsReceiptNote>
    {
        Task<GoodsReceiptNote> GetGrnWithDetailsAsync(int grnId);
        Task<List<GoodsReceiptNote>> GetGrnByPurchaseOrderAsync(int purchaseOrderId);
        Task<List<GoodsReceiptNote>> GetPendingGrnsAsync();
    }
}