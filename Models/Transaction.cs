using System.ComponentModel.DataAnnotations;

namespace ACMEPAY.API.Models
{
    public enum TransactionStatus
    {
        AUTHORIZED,
        CAPTURED,
        VOIDED
    }

    public class Transaction
    {
        [Key]
        public Guid Id { get; set; }

        public decimal Amount { get; set; }

        public string Currency { get; set; } = null!;

        // Masked card number (e.g. 411111******1111)
        public string MaskedCardNumber { get; set; } = null!;

        public string CardHolderName { get; set; } = null!;

        public TransactionStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Optional order reference
        public string? OrderReference { get; set; }
    }
}
