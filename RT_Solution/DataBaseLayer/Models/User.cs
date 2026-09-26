using System;
using System.Collections.Generic;

namespace DataBaseLayer.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string Role { get; set; } = null!;

    public string? Department { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int? RoleId { get; set; }

    public string? ProfileImage { get; set; }

    public int? CompanyId { get; set; }

    public int? ShopId { get; set; }

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<BatchQualityControl> BatchQualityControls { get; set; } = new List<BatchQualityControl>();

    public virtual ICollection<BatchTransferLog> BatchTransferLogs { get; set; } = new List<BatchTransferLog>();

    public virtual Company? Company { get; set; }

    public virtual ICollection<CycleCount> CycleCountCompletedByNavigations { get; set; } = new List<CycleCount>();

    public virtual ICollection<CycleCount> CycleCountStartedByNavigations { get; set; } = new List<CycleCount>();

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<GeneralLedger> GeneralLedgers { get; set; } = new List<GeneralLedger>();

    public virtual ICollection<GoodsReceiptNote> GoodsReceiptNoteReceivedByNavigations { get; set; } = new List<GoodsReceiptNote>();

    public virtual ICollection<GoodsReceiptNote> GoodsReceiptNoteVerifiedByNavigations { get; set; } = new List<GoodsReceiptNote>();

    public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public virtual ICollection<Location> Locations { get; set; } = new List<Location>();

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual ICollection<Postransaction> Postransactions { get; set; } = new List<Postransaction>();

    public virtual ICollection<ProductionEntry> ProductionEntries { get; set; } = new List<ProductionEntry>();

    public virtual ICollection<PurchaseOrder> PurchaseOrderApprovedByNavigations { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<PurchaseOrder> PurchaseOrderCreatedByNavigations { get; set; } = new List<PurchaseOrder>();

    public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();

    public virtual ICollection<Return> ReturnApprovedByNavigations { get; set; } = new List<Return>();

    public virtual ICollection<Return> ReturnProcessedByNavigations { get; set; } = new List<Return>();

    public virtual Role? RoleNavigation { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual Shop? Shop { get; set; }

    public virtual ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();

    public virtual ICollection<StockTransfer> StockTransferApprovedByNavigations { get; set; } = new List<StockTransfer>();

    public virtual ICollection<StockTransfer> StockTransferInitiatedByNavigations { get; set; } = new List<StockTransfer>();

    public virtual ICollection<StockTransfer> StockTransferReceivedByNavigations { get; set; } = new List<StockTransfer>();

    public virtual ICollection<Voucher> Vouchers { get; set; } = new List<Voucher>();
}
