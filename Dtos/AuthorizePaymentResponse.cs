namespace ACMEPAY.API.Dtos
{
    public class AuthorizePaymentResponse
    {
        public Guid Id { get; set; }
        public string Status { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;
        public string MaskedCardNumber { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
