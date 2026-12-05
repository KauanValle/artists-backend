using ArtistPlatform.Application.Common;
using ArtistPlatform.Application.Persistence;
using ArtistPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArtistPlatform.Application.Services;

public record CreateCouponDto(
    Guid TicketEventId,
    string Code,
    string DiscountType,
    decimal DiscountValue,
    int? MaxUses,
    DateTime? ExpiresAt);

public record UpdateCouponDto(
    string? Code,
    string? DiscountType,
    decimal? DiscountValue,
    int? MaxUses,
    DateTime? ExpiresAt,
    bool? IsActive);

public record CouponDto(
    Guid Id,
    Guid TicketEventId,
    string Code,
    string DiscountType,
    decimal DiscountValue,
    int? MaxUses,
    int UsedCount,
    DateTime? ExpiresAt,
    bool IsActive,
    DateTime CreatedAt);

/// <summary>Resultado da validação pública de um cupom.</summary>
public record CouponValidationDto(
    bool Valid,
    string? Message,
    string? DiscountType,
    decimal? DiscountValue,
    /// <summary>Valor final após desconto (para o total da compra).</summary>
    decimal? DiscountedTotal);

public interface IDiscountCouponService
{
    Task<List<CouponDto>> ListByEventAsync(Guid ticketEventId);
    Task<CouponDto> CreateAsync(CreateCouponDto dto);
    Task<CouponDto> UpdateAsync(Guid couponId, UpdateCouponDto dto);
    Task DeleteAsync(Guid couponId);
    /// <summary>Valida um cupom para o comprador. Não incrementa uso — isso só acontece no pagamento.</summary>
    Task<CouponValidationDto> ValidateAsync(Guid ticketEventId, string code, Guid eventTicketId, int quantity);
}

public class DiscountCouponService(IAppDbContext db) : IDiscountCouponService
{
    public async Task<List<CouponDto>> ListByEventAsync(Guid ticketEventId)
    {
        return await db.DiscountCoupons.AsNoTracking()
            .Where(c => c.TicketEventId == ticketEventId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CouponDto(
                c.Id, c.TicketEventId, c.Code, c.DiscountType,
                c.DiscountValue, c.MaxUses, c.UsedCount, c.ExpiresAt, c.IsActive, c.CreatedAt))
            .ToListAsync();
    }

    public async Task<CouponDto> CreateAsync(CreateCouponDto dto)
    {
        var code = NormalizeCode(dto.Code);
        if (string.IsNullOrWhiteSpace(code) || code.Length > 50)
            throw new ValidationException("Código do cupom inválido (máx. 50 caracteres).");

        if (dto.DiscountType is not (CouponDiscountType.Percentage or CouponDiscountType.Fixed))
            throw new ValidationException("Tipo de desconto inválido. Use 'Percentage' ou 'Fixed'.");

        if (dto.DiscountValue <= 0)
            throw new ValidationException("O valor do desconto deve ser maior que zero.");

        if (dto.DiscountType == CouponDiscountType.Percentage && dto.DiscountValue > 100)
            throw new ValidationException("O percentual de desconto não pode ser maior que 100%.");

        var exists = await db.DiscountCoupons.AsNoTracking()
            .AnyAsync(c => c.TicketEventId == dto.TicketEventId && c.Code == code);
        if (exists)
            throw new ValidationException($"Já existe um cupom com o código '{code}' neste evento.");

        var coupon = new DiscountCoupon
        {
            TicketEventId = dto.TicketEventId,
            Code = code,
            DiscountType = dto.DiscountType,
            DiscountValue = dto.DiscountValue,
            MaxUses = dto.MaxUses,
            ExpiresAt = dto.ExpiresAt,
        };
        db.DiscountCoupons.Add(coupon);
        await db.SaveChangesAsync();

        return ToDto(coupon);
    }

    public async Task<CouponDto> UpdateAsync(Guid couponId, UpdateCouponDto dto)
    {
        var coupon = await db.DiscountCoupons.FirstOrDefaultAsync(c => c.Id == couponId)
            ?? throw new NotFoundException("Cupom não encontrado.");

        if (dto.Code is not null)
        {
            var code = NormalizeCode(dto.Code);
            if (string.IsNullOrWhiteSpace(code) || code.Length > 50)
                throw new ValidationException("Código do cupom inválido.");
            var exists = await db.DiscountCoupons.AsNoTracking()
                .AnyAsync(c => c.TicketEventId == coupon.TicketEventId && c.Code == code && c.Id != couponId);
            if (exists)
                throw new ValidationException($"Já existe um cupom com o código '{code}' neste evento.");
            coupon.Code = code;
        }

        if (dto.DiscountType is not null)
        {
            if (dto.DiscountType is not (CouponDiscountType.Percentage or CouponDiscountType.Fixed))
                throw new ValidationException("Tipo de desconto inválido.");
            coupon.DiscountType = dto.DiscountType;
        }

        if (dto.DiscountValue.HasValue)
        {
            if (dto.DiscountValue.Value <= 0)
                throw new ValidationException("O valor do desconto deve ser maior que zero.");
            if (coupon.DiscountType == CouponDiscountType.Percentage && dto.DiscountValue.Value > 100)
                throw new ValidationException("O percentual de desconto não pode ser maior que 100%.");
            coupon.DiscountValue = dto.DiscountValue.Value;
        }

        if (dto.MaxUses.HasValue) coupon.MaxUses = dto.MaxUses.Value == 0 ? null : dto.MaxUses.Value;
        if (dto.ExpiresAt.HasValue) coupon.ExpiresAt = dto.ExpiresAt;
        if (dto.IsActive.HasValue) coupon.IsActive = dto.IsActive.Value;

        coupon.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ToDto(coupon);
    }

    public async Task DeleteAsync(Guid couponId)
    {
        var coupon = await db.DiscountCoupons.FirstOrDefaultAsync(c => c.Id == couponId)
            ?? throw new NotFoundException("Cupom não encontrado.");
        db.DiscountCoupons.Remove(coupon);
        await db.SaveChangesAsync();
    }

    public async Task<CouponValidationDto> ValidateAsync(Guid ticketEventId, string code, Guid eventTicketId, int quantity)
    {
        var normalized = NormalizeCode(code);
        var coupon = await db.DiscountCoupons.AsNoTracking()
            .FirstOrDefaultAsync(c => c.TicketEventId == ticketEventId && c.Code == normalized);

        if (coupon is null)
            return new CouponValidationDto(false, "Cupom não encontrado.", null, null, null);

        if (!coupon.IsActive)
            return new CouponValidationDto(false, "Este cupom está desativado.", null, null, null);

        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < DateTime.UtcNow)
            return new CouponValidationDto(false, "Este cupom expirou.", null, null, null);

        if (coupon.MaxUses.HasValue && coupon.UsedCount >= coupon.MaxUses.Value)
            return new CouponValidationDto(false, "Este cupom atingiu o limite de usos.", null, null, null);

        // Busca o preço do ingresso para calcular o total com desconto
        var ticket = await db.EventTickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == eventTicketId && t.TicketEventId == ticketEventId);
        if (ticket is null)
            return new CouponValidationDto(false, "Ingresso não encontrado.", null, null, null);

        var originalTotal = Math.Round(ticket.BuyerPrice * quantity, 2, MidpointRounding.AwayFromZero);
        var discountedTotal = CalculateDiscountedTotal(originalTotal, coupon);

        return new CouponValidationDto(true, "Cupom válido!", coupon.DiscountType, coupon.DiscountValue, discountedTotal);
    }

    /// <summary>Aplica o cupom a um pedido: incrementa uso e retorna o total com desconto. Lança se inválido.</summary>
    internal async Task<(decimal discountedTotal, decimal discountAmount, Guid couponId)> ApplyAsync(
        Guid ticketEventId, string code, decimal originalTotal)
    {
        var normalized = NormalizeCode(code);
        var coupon = await db.DiscountCoupons
            .FirstOrDefaultAsync(c => c.TicketEventId == ticketEventId && c.Code == normalized)
            ?? throw new ValidationException("Cupom não encontrado.");

        if (!coupon.IsActive)
            throw new ValidationException("Este cupom está desativado.");
        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < DateTime.UtcNow)
            throw new ValidationException("Este cupom expirou.");
        if (coupon.MaxUses.HasValue && coupon.UsedCount >= coupon.MaxUses.Value)
            throw new ValidationException("Este cupom atingiu o limite de usos.");

        var discountedTotal = CalculateDiscountedTotal(originalTotal, coupon);
        var discountAmount = originalTotal - discountedTotal;

        coupon.UsedCount++;
        coupon.UpdatedAt = DateTime.UtcNow;

        return (discountedTotal, discountAmount, coupon.Id);
    }

    private static decimal CalculateDiscountedTotal(decimal originalTotal, DiscountCoupon coupon)
    {
        decimal discount;
        if (coupon.DiscountType == CouponDiscountType.Percentage)
            discount = Math.Round(originalTotal * coupon.DiscountValue / 100m, 2, MidpointRounding.AwayFromZero);
        else
            discount = coupon.DiscountValue;

        return Math.Max(0, originalTotal - discount);
    }

    private static string NormalizeCode(string code) =>
        (code ?? string.Empty).Trim().ToUpperInvariant().Replace(" ", "");

    private static CouponDto ToDto(DiscountCoupon c) =>
        new(c.Id, c.TicketEventId, c.Code, c.DiscountType, c.DiscountValue,
            c.MaxUses, c.UsedCount, c.ExpiresAt, c.IsActive, c.CreatedAt);
}
