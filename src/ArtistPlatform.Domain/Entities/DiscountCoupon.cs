using ArtistPlatform.Domain.Common;

namespace ArtistPlatform.Domain.Entities;

/// <summary>
/// Cupom de desconto para ingressos. Pode ser percentual ou valor fixo.
/// Vinculado a um TicketEvent específico (produtor cria para seus eventos).
/// </summary>
public class DiscountCoupon : BaseEntity
{
    /// <summary>Evento ao qual o cupom pertence.</summary>
    public Guid TicketEventId { get; set; }

    /// <summary>Código do cupom (uppercase, sem espaços). Ex: "PROMO10".</summary>
    public string Code { get; set; } = default!;

    /// <summary>"Percentage" ou "Fixed".</summary>
    public string DiscountType { get; set; } = CouponDiscountType.Percentage;

    /// <summary>Valor do desconto: porcentagem (0-100) ou valor fixo em reais.</summary>
    public decimal DiscountValue { get; set; }

    /// <summary>Número máximo de usos (null = ilimitado).</summary>
    public int? MaxUses { get; set; }

    /// <summary>Quantas vezes já foi utilizado.</summary>
    public int UsedCount { get; set; }

    /// <summary>Data de expiração (null = sem expiração).</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Cupom ativo para uso.</summary>
    public bool IsActive { get; set; } = true;
}

public static class CouponDiscountType
{
    public const string Percentage = "Percentage";
    public const string Fixed = "Fixed";
}
