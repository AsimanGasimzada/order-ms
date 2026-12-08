namespace order_management_system.Models;

public class CustomerDetailsViewModel
{
    public Customer Customer { get; set; } = null!;
    public decimal CurrentDebt { get; set; }
    public List<CustomerDebtTransaction> Transactions { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
