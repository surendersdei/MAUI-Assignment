namespace AbhaMicroservice.Domain.Entities;

public class ConsentRequest
{
    public string RequestId { get; set; } = string.Empty;
    public string PatientAbhaAddress { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string HipId { get; set; } = string.Empty;
    public string HiuId { get; set; } = string.Empty;
    public DateTime DateFrom { get; set; }
    public DateTime DateTo { get; set; }
    public DateTime ExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
