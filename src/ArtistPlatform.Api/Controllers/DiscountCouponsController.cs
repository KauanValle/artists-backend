using ArtistPlatform.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtistPlatform.Api.Controllers;

/// <summary>CRUD de cupons de desconto (admin).</summary>
[ApiController]
[Route("api/admin/discount-coupons")]
[Authorize(Roles = "Admin")]
public class AdminDiscountCouponsController(IDiscountCouponService couponService) : ControllerBase
{
    [HttpGet("{ticketEventId:guid}")]
    public async Task<ActionResult<List<CouponDto>>> List(Guid ticketEventId)
        => Ok(await couponService.ListByEventAsync(ticketEventId));

    [HttpPost]
    public async Task<ActionResult<CouponDto>> Create([FromBody] CreateCouponDto dto)
        => Ok(await couponService.CreateAsync(dto));

    [HttpPut("{couponId:guid}")]
    public async Task<ActionResult<CouponDto>> Update(Guid couponId, [FromBody] UpdateCouponDto dto)
        => Ok(await couponService.UpdateAsync(couponId, dto));

    [HttpDelete("{couponId:guid}")]
    public async Task<ActionResult> Delete(Guid couponId)
    {
        await couponService.DeleteAsync(couponId);
        return NoContent();
    }
}

/// <summary>Validação pública de cupom (sem login).</summary>
[ApiController]
[Route("api/public/ticket-events/{ticketEventId:guid}/coupons")]
public class PublicCouponsController(IDiscountCouponService couponService) : ControllerBase
{
    public record ValidateCouponRequest(string Code, Guid EventTicketId, int Quantity);

    [HttpPost("validate")]
    public async Task<ActionResult<CouponValidationDto>> Validate(
        Guid ticketEventId, [FromBody] ValidateCouponRequest req)
        => Ok(await couponService.ValidateAsync(ticketEventId, req.Code, req.EventTicketId, req.Quantity));
}
