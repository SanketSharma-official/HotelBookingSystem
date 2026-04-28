using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HotelBookingSystem.Services;
using HotelBookingSystem.DTO;
using HotelBookingSystem.Exceptions;

namespace HotelBookingSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
        => _paymentService = paymentService;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAllPayments()
    {
        try
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(payments);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<PaymentDto>> GetPaymentById(int id)
    {
        try
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);
            return payment == null ? NotFound() : Ok(payment);
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<PaymentDto>> ProcessPayment([FromBody] PaymentCreateDto dto)
    {
        try
        {
            var created = await _paymentService.ProcessPaymentAsync(dto.BookingId);
            return CreatedAtAction(nameof(GetPaymentById), new { id = created.Id }, created);
        }
        catch (NotFoundException ex)    { return NotFound(ex.Message); }
        catch (BadRequestException ex)  { return BadRequest(ex.Message); }
        catch (ConcurrencyException ex) { return Conflict(ex.Message); }
        catch (Exception ex)            { return BadRequest(ex.Message); }
    }

    [HttpPost("{id}/refund")]
    [Authorize]
    public async Task<ActionResult<PaymentDto>> RefundPayment(int id)
    {
        try
        {
            var refunded = await _paymentService.RefundPaymentAsync(id);
            return Ok(refunded);
        }
        catch (NotFoundException ex)    { return NotFound(ex.Message); }
        catch (BadRequestException ex)  { return BadRequest(ex.Message); }
        catch (ConcurrencyException ex) { return Conflict(ex.Message); }
        catch (Exception ex)            { return BadRequest(ex.Message); }
    }
}