namespace ACMEPAY.API.Dtos
{
    public class AuthorizePaymentRequest
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;
        public string CardNumber { get; set; } = null!;
        public string CardHolderName { get; set; } = null!;
        public int ExpirationMonth { get; set; }
        public int ExpirationYear { get; set; }
        public string Cvv { get; set; } = null!;
        public string OrderReference { get; set; } = null!;
    }
}
