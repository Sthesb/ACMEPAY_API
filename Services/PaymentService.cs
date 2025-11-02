using ACMEPAY.API.Data;
using ACMEPAY.API.Dtos;
using ACMEPAY.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ACMEPAY.API.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _db;
        public PaymentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Transaction> AuthorizeAsync(AuthorizePaymentRequest request)
        {
            // Validate Luhn optionally
            if (!IsLuhnValid(request.CardNumber))
                throw new ArgumentException("Invalid card number");

            var now = DateTime.UtcNow;
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                Amount = request.Amount,
                Currency = request.Currency.ToUpper(),
                MaskedCardNumber = MaskCard(request.CardNumber),
                CardHolderName = request.CardHolderName,
                Status = TransactionStatus.AUTHORIZED,
                CreatedAt = now,
                UpdatedAt = now,
                OrderReference = request.OrderReference
            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();
            return transaction;
        }

        public async Task<(IEnumerable<Transaction> items, int total)> ListAsync(int page, int pageSize)
        {
            var query = _db.Transactions.OrderByDescending(t => t.CreatedAt);
            var total = await query.CountAsync();
            var items = await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        public async Task<Transaction?> GetByIdAsync(Guid id)
        {
            return await _db.Transactions.FindAsync(id);
        }

        public async Task<Transaction?> CaptureAsync(Guid id)
        {
            var tx = await _db.Transactions.FindAsync(id);
            if (tx == null) return null;
            if (tx.Status != TransactionStatus.AUTHORIZED) throw new InvalidOperationException("Only AUTHORIZED transactions can be captured");
            tx.Status = TransactionStatus.CAPTURED;
            tx.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return tx;
        }

        public async Task<Transaction?> VoidAsync(Guid id)
        {
            var tx = await _db.Transactions.FindAsync(id);
            if (tx == null) return null;
            if (tx.Status != TransactionStatus.AUTHORIZED) throw new InvalidOperationException("Only AUTHORIZED transactions can be voided");
            tx.Status = TransactionStatus.VOIDED;
            tx.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return tx;
        }

        // Masking: keep first 6 and last 4, replace middle with stars
        private static string MaskCard(string cardNumber)
        {
            var clean = new string(cardNumber.Where(char.IsDigit).ToArray());
            if (clean.Length < 10) return clean; // fallback
            var first6 = clean.Substring(0, Math.Min(6, clean.Length));
            var last4 = clean.Substring(clean.Length - 4, 4);
            var maskedMiddle = new string('*', Math.Max(6, clean.Length - 10));
            return first6 + maskedMiddle + last4;
        }

        // Luhn check
        private static bool IsLuhnValid(string number)
        {
            var digits = number.Where(char.IsDigit).Select(c => c - '0').Reverse().ToArray();
            int sum = 0;
            for (int i = 0; i < digits.Length; i++)
            {
                int d = digits[i];
                if (i % 2 == 1)
                {
                    d *= 2;
                    if (d > 9) d -= 9;
                }
                sum += d;
            }
            return sum % 10 == 0;
        }
    }
}
