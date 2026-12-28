using System.ComponentModel.DataAnnotations;

namespace Variant8App.Models;

public class Subscription
{
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string ServiceName { get; set; } = "";
    public decimal MonthlyPrice { get; set; }
    public DateTime NextBillingDate { get; set; } = DateTime.Today;
    public bool IsActive { get; set; } = true;
}
