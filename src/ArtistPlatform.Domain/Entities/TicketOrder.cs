using ArtistPlatform.Domain.Common;

namespace ArtistPlatform.Domain.Entities;

/// <summary>
/// Pedido de compra de ingressos feito na página pública do evento (sem login).
/// Nesta etapa o pedido nasce "AwaitingPayment" e já reserva o estoque; o pagamento entra depois.
/// </summary>
public class TicketOrder : BaseEntity
{
    public Guid TicketEventId { get; set; }
    public Guid EventTicketId { get; set; }

    public string BuyerName { get; set; } = default!;
    /// <summary>Somente dígitos (DDD + número).</summary>
    public string BuyerPhone { get; set; } = default!;
    public string BuyerEmail { get; set; } = default!;
    /// <summary>Somente dígitos (11). Vazio para estrangeiros sem CPF.</summary>
    public string BuyerCpf { get; set; } = default!;

    /// <summary>Comprador estrangeiro (sem CPF obrigatório).</summary>
    public bool IsForeigner { get; set; }

    public int Quantity { get; set; }

    /// <summary>Preço unitário pago pelo comprador no momento da compra (snapshot).</summary>
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }

    /// <summary>Valor do desconto aplicado pelo cupom.</summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>Id do cupom utilizado (null se nenhum).</summary>
    public Guid? CouponId { get; set; }

    public string Status { get; set; } = TicketOrderStatus.AwaitingPayment;

    /// <summary>Id da transação / link no InfinityPay.</summary>
    public string? TransactionId { get; set; }

    /// <summary>Link de checkout do InfinityPay (reaproveitado se o comprador voltar ao pagamento).</summary>
    public string? CheckoutUrl { get; set; }

    public DateTime? PaidAt { get; set; }
}

public static class TicketOrderStatus
{
    public const string AwaitingPayment = "AwaitingPayment";
    public const string Paid = "Paid";
    public const string Cancelled = "Cancelled";
}
