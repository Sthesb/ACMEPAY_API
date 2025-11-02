using ACMEPAY.API.Dtos;
using ACMEPAY.API.Models;
using ACMEPAY.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ACMEPAY.API.Controllers
{
    [ApiController]
    [Route("api/v1/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _svc;
        public PaymentsController(IPaymentService svc)
        {
            _svc = svc;
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> Authorize([FromBody] AuthorizePaymentRequest request)
        {
            try
            {
                var tx = await _svc.AuthorizeAsync(request);
                var resp = new AuthorizePaymentResponse
                {
                    Id = tx.Id,
                    Status = tx.Status.ToString(),
                    Amount = tx.Amount,
                    Currency = tx.Currency,
                    MaskedCardNumber = tx.MaskedCardNumber,
                    CreatedAt = tx.CreatedAt
                };
                return CreatedAtAction(nameof(GetById), new { id = tx.Id }, resp);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = "Validation failed", message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Server error", message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var (items, total) = await _svc.ListAsync(page, pageSize);
            var result = new
            {
                total,
                page,
                pageSize,
                items = items.Select(i => new {
                    id = i.Id,
                    amount = i.Amount,
                    currency = i.Currency,
                    maskedCardNumber = i.MaskedCardNumber,
                    cardHolderName = i.CardHolderName,
                    status = i.Status.ToString(),
                    orderReference = i.OrderReference,
                    createdAt = i.CreatedAt,
                    updatedAt = i.UpdatedAt
                })
            };
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var tx = await _svc.GetByIdAsync(id);
            if (tx == null) return NotFound(new { error = "Not found", message = "Transaction not found" });
            return Ok(new {
                id = tx.Id,
                amount = tx.Amount,
                currency = tx.Currency,
                maskedCardNumber = tx.MaskedCardNumber,
                cardHolderName = tx.CardHolderName,
                status = tx.Status.ToString(),
                orderReference = tx.OrderReference,
                createdAt = tx.CreatedAt,
                updatedAt = tx.UpdatedAt
            });
        }

        [HttpPost("{id:guid}/capture")]
        public async Task<IActionResult> Capture(Guid id)
        {
            try
            {
                var tx = await _svc.CaptureAsync(id);
                if (tx == null) return NotFound(new { error = "Not found", message = "Transaction not found" });
                return Ok(new { id = tx.Id, status = tx.Status.ToString(), updatedAt = tx.UpdatedAt });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = "Invalid operation", message = ex.Message });
            }
        }

        [HttpPost("{id:guid}/void")]
        public async Task<IActionResult> Void(Guid id)
        {
            try
            {
                var tx = await _svc.VoidAsync(id);
                if (tx == null) return NotFound(new { error = "Not found", message = "Transaction not found" });
                return Ok(new { id = tx.Id, status = tx.Status.ToString(), updatedAt = tx.UpdatedAt });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = "Invalid operation", message = ex.Message });
            }
        }
    }
}
