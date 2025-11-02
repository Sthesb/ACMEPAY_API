using ACMEPAY.API.Dtos;
using ACMEPAY.API.Models;

namespace ACMEPAY.API.Services
{
    public interface IPaymentService
    {
        Task<Transaction> AuthorizeAsync(AuthorizePaymentRequest request);
        Task<(IEnumerable<Transaction> items, int total)> ListAsync(int page, int pageSize);
        Task<Transaction?> GetByIdAsync(Guid id);
        Task<Transaction?> CaptureAsync(Guid id);
        Task<Transaction?> VoidAsync(Guid id);
    }
}
