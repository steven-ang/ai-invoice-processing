using AiInvoice.Application.Invoices.DTOs;
using AiInvoice.Application.Invoices.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace AiInvoice.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly InvoiceService _invoiceService;
        public record RejectInvoiceRequest(string Reason);

        public InvoicesController(InvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)] // Limit to 10 MB
        public async Task<ActionResult<InvoiceDto>> Upload(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please upload an invoice PDF.");
            }

            if (!string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only PDF files are supported.");
            }

            await using var stream = file.OpenReadStream();

            var invoice = await _invoiceService.UploadAsync(Path.GetFileName(file.FileName), stream, cancellationToken);

            return Ok(invoice);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<InvoiceDto>>> GetAll(CancellationToken cancellationToken)
        {
            var invoices = await _invoiceService.GetAllAsync(cancellationToken);

            return Ok(invoices);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<InvoiceDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceService.GetByIdAsync(id, cancellationToken);

            if (invoice == null)
            {
                return NotFound(new
                {
                    Message = $"Invoice {id} was not found."
                });
            }

            return Ok(invoice);
        }

        [HttpPost("{id:guid}/approve")]
        public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _invoiceService.ApproveAsync(id, cancellationToken);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }

        [HttpPost("{id:guid}/reject")]
        public async Task<IActionResult> Reject(Guid id, [FromBody] RejectInvoiceRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                return BadRequest("Rejection reason is required.");
            }

            try
            {
                var result = await _invoiceService.RejectAsync(id, request.Reason, cancellationToken);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { Message = ex.Message });
            }
        }
    }
}
