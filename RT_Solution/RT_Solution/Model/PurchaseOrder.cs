using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace RT_Solution.Model
{
    public class PurchaseOrderViewModel
    {
        public int PurchaseOrderId { get; set; }
        public string Ponumber { get; set; }
        public string SupplierName { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDelivery { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }

    public class PurchaseModel
    {
        public List<PurchaseOrderViewModel> PurchaseOrders { get; set; } = new();
        public int TotalOrders { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class ReceiveOrderModel
    {
        public int OrderId { get; set; }
        public List<DataBaseLayer.Models.PurchaseOrderDetail> Details { get; set; }
    }
}
