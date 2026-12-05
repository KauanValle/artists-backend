using ArtistPlatform.Domain.Entities;
using ArtistPlatform.Domain.Enums;
using ArtistPlatform.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArtistPlatform.Infrastructure.Data;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        // Contas existentes e novas nascem gratuitas; o webhook da assinatura promove para Assinante.
        builder.Property(u => u.SubscriptionTier).HasDefaultValue(SubscriptionTier.Gratuito);
    }
}

public class ArtistConfiguration : IEntityTypeConfiguration<Artist>
{
    public void Configure(EntityTypeBuilder<Artist> builder)
    {
        builder.ToTable("Artists");
        builder.Property(a => a.Name).HasMaxLength(160).IsRequired();
        builder.Property(a => a.ArtisticName).HasMaxLength(160).IsRequired();
        builder.Property(a => a.City).HasMaxLength(120).IsRequired();
        builder.Property(a => a.State).HasMaxLength(2).IsRequired();
        builder.Property(a => a.Phone).HasMaxLength(20).IsRequired();
        builder.Property(a => a.ProfilePhotoUrl).HasMaxLength(500);
        builder.HasIndex(a => a.UserId).IsUnique();
        builder.HasOne(a => a.Category).WithMany().HasForeignKey(a => a.CategoryId);
        builder.Property(a => a.TravelTimeMinutes).HasDefaultValue(0);
        builder.Property(a => a.AceitaNegociarPropostas).HasDefaultValue(true);
    }
}

public class ArtistProfileConfiguration : IEntityTypeConfiguration<ArtistProfile>
{
    public void Configure(EntityTypeBuilder<ArtistProfile> builder)
    {
        builder.ToTable("ArtistProfiles");
        builder.Property(p => p.Slug).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(4000);
        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => p.ArtistId).IsUnique();
    }
}

public class ArtistCategoryConfiguration : IEntityTypeConfiguration<ArtistCategory>
{
    public void Configure(EntityTypeBuilder<ArtistCategory> builder)
    {
        builder.ToTable("ArtistCategories");
        builder.Property(c => c.Name).HasMaxLength(80).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(80).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();
    }
}

public class ArtistAvailabilityConfiguration : IEntityTypeConfiguration<ArtistAvailability>
{
    public void Configure(EntityTypeBuilder<ArtistAvailability> builder)
    {
        builder.ToTable("ArtistAvailabilities");
        builder.Property(a => a.Note).HasMaxLength(500);
        builder.HasIndex(a => new { a.ArtistId, a.Date });
    }
}

public class ArtistFeeConfiguration : IEntityTypeConfiguration<ArtistFee>
{
    public void Configure(EntityTypeBuilder<ArtistFee> builder)
    {
        builder.ToTable("ArtistFees");
        builder.Property(f => f.Price).HasPrecision(12, 2);
        builder.Property(f => f.Description).HasMaxLength(300);
        builder.HasIndex(f => f.ArtistId);
    }
}

public class ContractorConfiguration : IEntityTypeConfiguration<Contractor>
{
    public void Configure(EntityTypeBuilder<Contractor> builder)
    {
        builder.ToTable("Contractors");
        builder.Property(c => c.Name).HasMaxLength(160).IsRequired();
        builder.Property(c => c.CompanyName).HasMaxLength(160);
        builder.Property(c => c.Phone).HasMaxLength(20);
        builder.Property(c => c.City).HasMaxLength(120);
        builder.Property(c => c.State).HasMaxLength(2);
        builder.HasIndex(c => c.UserId).IsUnique();
    }
}

public class BookingAddonConfiguration : IEntityTypeConfiguration<BookingAddon>
{
    public void Configure(EntityTypeBuilder<BookingAddon> builder)
    {
        builder.ToTable("BookingAddons");
        builder.Property(a => a.Name).HasMaxLength(200).IsRequired();
        builder.Property(a => a.ShareValue).HasPrecision(12, 2);
        builder.Property(a => a.Amount).HasPrecision(12, 2);
        builder.HasIndex(a => a.BookingRequestId);
    }
}

public class AppSettingConfiguration : IEntityTypeConfiguration<AppSetting>
{
    public void Configure(EntityTypeBuilder<AppSetting> builder)
    {
        builder.ToTable("AppSettings");
        builder.HasKey(s => s.Key);
        builder.Property(s => s.Key).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Value).HasMaxLength(2000);
    }
}

public class SignatureContractConfiguration : IEntityTypeConfiguration<SignatureContract>
{
    public void Configure(EntityTypeBuilder<SignatureContract> builder)
    {
        builder.ToTable("SignatureContracts");
        builder.Property(c => c.ContractText).IsRequired();
        builder.Property(c => c.ContentHash).HasMaxLength(64).IsRequired();
        builder.Property(c => c.ArtistName).HasMaxLength(200).IsRequired();
        builder.Property(c => c.ArtistDocument).HasMaxLength(40);
        builder.Property(c => c.ArtistAddress).HasMaxLength(300);
        builder.Property(c => c.ArtistContact).HasMaxLength(200);
        builder.Property(c => c.ContractorName).HasMaxLength(200);
        builder.Property(c => c.ContractorDocument).HasMaxLength(40);
        builder.Property(c => c.ContractorRepresentative).HasMaxLength(200);
        builder.Property(c => c.ContractorAddress).HasMaxLength(300);
        builder.Property(c => c.ContractorContact).HasMaxLength(200);
        builder.Property(c => c.PaymentTerms).HasMaxLength(500);
        builder.Property(c => c.ArtistSignedName).HasMaxLength(200);
        builder.Property(c => c.ArtistIp).HasMaxLength(64);
        builder.Property(c => c.ArtistUserAgent).HasMaxLength(400);
        builder.HasIndex(c => c.BookingRequestId).IsUnique();
        builder.HasIndex(c => c.ArtistId);
        builder.HasIndex(c => c.ContractorAccessToken).IsUnique();
    }
}

public class BillingConfiguration : IEntityTypeConfiguration<Billing>
{
    public void Configure(EntityTypeBuilder<Billing> builder)
    {
        builder.ToTable("Billings");
        builder.Property(b => b.CheckoutSessionId).HasMaxLength(100).IsRequired();
        builder.Property(b => b.Link).HasMaxLength(500).IsRequired();
        builder.Property(b => b.Status).HasMaxLength(50).IsRequired();
        builder.HasIndex(b => b.CheckoutSessionId).IsUnique();
        builder.HasIndex(b => b.UserId);
    }
}

public class EventConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("Events");
        builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Location).HasMaxLength(300);
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.HasIndex(e => new { e.ArtistId, e.StartDateTime });
        builder.HasIndex(e => e.BookingRequestId);
    }
}

public class ArtistSocialLinkConfiguration : IEntityTypeConfiguration<ArtistSocialLink>
{
    public void Configure(EntityTypeBuilder<ArtistSocialLink> builder)
    {
        builder.ToTable("ArtistSocialLinks");
        builder.Property(l => l.Platform).HasMaxLength(40).IsRequired();
        builder.Property(l => l.Handle).HasMaxLength(100).IsRequired();
        // Uma entrada por rede social do artista.
        builder.HasIndex(l => new { l.ArtistId, l.Platform }).IsUnique();
    }
}

public class ArtistEpkConfiguration : IEntityTypeConfiguration<ArtistEpk>
{
    public void Configure(EntityTypeBuilder<ArtistEpk> builder)
    {
        builder.ToTable("ArtistEpks");
        builder.Property(e => e.Bio).HasMaxLength(4000);
        builder.Property(e => e.SpotifyUrl).HasMaxLength(500);
        builder.Property(e => e.YouTubeUrl).HasMaxLength(500);
        builder.Property(e => e.SoundCloudUrl).HasMaxLength(500);
        builder.Property(e => e.SpotifyPlaylistUrl).HasMaxLength(500);
        // Um EPK por artista.
        builder.HasIndex(e => e.ArtistId).IsUnique();
    }
}

public class ReviewPhotoConfiguration : IEntityTypeConfiguration<ReviewPhoto>
{
    public void Configure(EntityTypeBuilder<ReviewPhoto> builder)
    {
        builder.ToTable("ReviewPhotos");
        builder.Property(p => p.Url).HasMaxLength(500);
        builder.HasIndex(p => p.ReviewId);
    }
}

public class ShowPaymentConfiguration : IEntityTypeConfiguration<ShowPayment>
{
    public void Configure(EntityTypeBuilder<ShowPayment> builder)
    {
        builder.ToTable("ShowPayments");
        builder.Property(p => p.Amount).HasPrecision(12, 2);
        builder.Property(p => p.TaxaPercentual).HasPrecision(5, 2);
        builder.Property(p => p.TaxaValor).HasPrecision(12, 2);
        builder.Property(p => p.ValorTotal).HasPrecision(12, 2);
        builder.Property(p => p.TransactionId).HasMaxLength(200);
        builder.Property(p => p.CheckoutUrl).HasMaxLength(500);
        builder.HasIndex(p => p.BookingRequestId);
        // O webhook localiza o pagamento por TransactionId (id do link no InfinityPay).
        builder.HasIndex(p => p.TransactionId);
    }
}

public class BookingRequestConfiguration : IEntityTypeConfiguration<BookingRequest>
{
    public void Configure(EntityTypeBuilder<BookingRequest> builder)
    {
        builder.ToTable("BookingRequests");
        builder.Property(b => b.Location).HasMaxLength(300).IsRequired();
        builder.Property(b => b.Message).HasMaxLength(2000);
        builder.Property(b => b.Budget).HasPrecision(12, 2);
        builder.Property(b => b.GuestName).HasMaxLength(160);
        builder.Property(b => b.GuestCompanyName).HasMaxLength(160);
        builder.Property(b => b.GuestPhone).HasMaxLength(20);
        builder.HasIndex(b => new { b.ArtistId, b.Status });
        builder.HasIndex(b => new { b.ContractorId, b.Status });
    }
}

public class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
{
    public void Configure(EntityTypeBuilder<Proposal> builder)
    {
        builder.ToTable("Proposals");
        builder.Property(p => p.TravelCost).HasPrecision(12, 2);
        builder.Property(p => p.EquipmentCost).HasPrecision(12, 2);
        builder.Property(p => p.Discount).HasPrecision(12, 2);
        builder.Property(p => p.FinalAmount).HasPrecision(12, 2);
        builder.Property(p => p.Notes).HasMaxLength(2000);
        builder.HasIndex(p => p.BookingRequestId);
        builder.HasMany(p => p.Items).WithOne().HasForeignKey(i => i.ProposalId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class ProposalItemConfiguration : IEntityTypeConfiguration<ProposalItem>
{
    public void Configure(EntityTypeBuilder<ProposalItem> builder)
    {
        builder.ToTable("ProposalItems");
        builder.Property(i => i.Description).HasMaxLength(300).IsRequired();
        builder.Property(i => i.Amount).HasPrecision(12, 2);
    }
}

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");
        builder.HasIndex(c => c.BookingRequestId).IsUnique();
        builder.HasMany(c => c.Messages).WithOne().HasForeignKey(m => m.ConversationId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");
        builder.Property(m => m.Content).HasMaxLength(4000).IsRequired();
        builder.HasIndex(m => new { m.ConversationId, m.CreatedAt });
    }
}

public class FinancialTransactionConfiguration : IEntityTypeConfiguration<FinancialTransaction>
{
    public void Configure(EntityTypeBuilder<FinancialTransaction> builder)
    {
        builder.ToTable("FinancialTransactions");
        builder.Property(t => t.Category).HasMaxLength(80).IsRequired();
        builder.Property(t => t.Amount).HasPrecision(12, 2);
        builder.Property(t => t.Notes).HasMaxLength(2000);
        builder.HasIndex(t => new { t.ArtistId, t.Type });
        builder.HasIndex(t => new { t.ArtistId, t.Status });
    }
}

public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.ToTable("TeamMembers");
        builder.Property(m => m.AllocationType).HasDefaultValue(AllocationType.Interno);
        builder.Property(m => m.Name).HasMaxLength(160).IsRequired();
        builder.Property(m => m.PhotoUrl).HasMaxLength(500);
        builder.Property(m => m.Role).HasMaxLength(80);
        builder.Property(m => m.Phone).HasMaxLength(20);
        builder.Property(m => m.Email).HasMaxLength(160);
        builder.Property(m => m.DefaultShareValue).HasPrecision(12, 2);
        builder.Property(m => m.Notes).HasMaxLength(1000);
        builder.HasIndex(m => m.ArtistId);
    }
}

public class EventTeamShareConfiguration : IEntityTypeConfiguration<EventTeamShare>
{
    public void Configure(EntityTypeBuilder<EventTeamShare> builder)
    {
        builder.ToTable("EventTeamShares");
        builder.Property(s => s.ShareValue).HasPrecision(12, 2);
        builder.HasIndex(s => new { s.EventId, s.TeamMemberId }).IsUnique();
    }
}

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("Equipment");
        builder.Property(e => e.AllocationType).HasDefaultValue(AllocationType.Interno);
        builder.Property(e => e.ShareType).HasDefaultValue(ShareType.Fixed);
        builder.Property(e => e.ShareValue).HasPrecision(12, 2).HasDefaultValue(0m);
        builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        builder.Property(e => e.Category).HasMaxLength(80);
        builder.Property(e => e.Brand).HasMaxLength(80);
        builder.Property(e => e.Model).HasMaxLength(80);
        builder.Property(e => e.Identifier).HasMaxLength(80);
        builder.Property(e => e.WeightKg).HasPrecision(8, 2);
        builder.Property(e => e.Value).HasPrecision(12, 2);
        builder.Property(e => e.Notes).HasMaxLength(1000);
        builder.HasIndex(e => e.ArtistId);
    }
}

public class EventEquipmentConfiguration : IEntityTypeConfiguration<EventEquipment>
{
    public void Configure(EntityTypeBuilder<EventEquipment> builder)
    {
        builder.ToTable("EventEquipment");
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.HasIndex(x => new { x.EventId, x.EquipmentId }).IsUnique();
    }
}

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");
        builder.Property(r => r.Comment).HasMaxLength(2000);
        builder.HasIndex(r => new { r.EventId, r.ContractorId }).IsUnique();
        builder.HasIndex(r => r.ArtistId);
    }
}

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.ToTable("Favorites");
        builder.HasIndex(f => new { f.ContractorId, f.ArtistId }).IsUnique();
    }
}

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.Property(n => n.Title).HasMaxLength(200).IsRequired();
        builder.Property(n => n.Message).HasMaxLength(500).IsRequired();
        builder.Property(n => n.Link).HasMaxLength(300);
        builder.HasIndex(n => new { n.UserId, n.IsRead });
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.Property(t => t.Token).HasMaxLength(200).IsRequired();
        builder.HasIndex(t => t.Token).IsUnique();
        builder.HasIndex(t => t.UserId);
    }
}

public class TicketEventConfiguration : IEntityTypeConfiguration<TicketEvent>
{
    public void Configure(EntityTypeBuilder<TicketEvent> builder)
    {
        builder.ToTable("TicketEvents");
        builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        builder.Property(e => e.ImageUrl).HasMaxLength(500).IsRequired();
        builder.Property(e => e.Category).HasMaxLength(60).IsRequired();
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.Property(e => e.VenueName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Cep).HasMaxLength(9).IsRequired();
        builder.Property(e => e.Street).HasMaxLength(200).IsRequired();
        builder.Property(e => e.Number).HasMaxLength(20).IsRequired();
        builder.Property(e => e.Complement).HasMaxLength(100);
        builder.Property(e => e.Neighborhood).HasMaxLength(120).IsRequired();
        builder.Property(e => e.City).HasMaxLength(120).IsRequired();
        builder.Property(e => e.State).HasMaxLength(2).IsRequired();
        builder.Property(e => e.ProducerName).HasMaxLength(200).IsRequired();
        builder.Property(e => e.ProducerDescription).HasMaxLength(1000);
        builder.HasIndex(e => new { e.OwnerUserId, e.StartDate });
    }
}

public class EventTicketConfiguration : IEntityTypeConfiguration<EventTicket>
{
    public void Configure(EntityTypeBuilder<EventTicket> builder)
    {
        builder.ToTable("EventTickets");
        builder.Property(t => t.Title).HasMaxLength(120).IsRequired();
        builder.Property(t => t.ReceiveAmount).HasPrecision(12, 2);
        builder.Property(t => t.FeePercent).HasPrecision(5, 2);
        builder.Property(t => t.BuyerPrice).HasPrecision(12, 2);
        builder.Property(t => t.Description).HasMaxLength(1000);
        builder.HasOne<TicketEvent>()
            .WithMany(e => e.Tickets)
            .HasForeignKey(t => t.TicketEventId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(t => t.TicketEventId);
    }
}

public class TicketOrderConfiguration : IEntityTypeConfiguration<TicketOrder>
{
    public void Configure(EntityTypeBuilder<TicketOrder> builder)
    {
        builder.ToTable("TicketOrders");
        builder.Property(o => o.BuyerName).HasMaxLength(200).IsRequired();
        builder.Property(o => o.BuyerPhone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.BuyerEmail).HasMaxLength(200).IsRequired();
        builder.Property(o => o.BuyerCpf).HasMaxLength(11).IsRequired();
        builder.Property(o => o.UnitPrice).HasPrecision(12, 2);
        builder.Property(o => o.TotalAmount).HasPrecision(12, 2);
        builder.Property(o => o.DiscountAmount).HasPrecision(10, 2);
        builder.Property(o => o.Status).HasMaxLength(20).IsRequired();
        builder.Property(o => o.TransactionId).HasMaxLength(100);
        builder.Property(o => o.CheckoutUrl).HasMaxLength(1000);
        builder.HasOne<EventTicket>()
            .WithMany()
            .HasForeignKey(o => o.EventTicketId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(o => o.EventTicketId);
        builder.HasIndex(o => o.TicketEventId);
    }
}

public class IssuedTicketConfiguration : IEntityTypeConfiguration<IssuedTicket>
{
    public void Configure(EntityTypeBuilder<IssuedTicket> builder)
    {
        builder.ToTable("IssuedTickets");
        builder.Property(t => t.Code).HasMaxLength(16).IsRequired();
        builder.Property(t => t.CheckedInBy).HasMaxLength(120);
        builder.HasOne<TicketOrder>()
            .WithMany()
            .HasForeignKey(t => t.TicketOrderId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(t => t.Code).IsUnique();
        builder.HasIndex(t => new { t.TicketOrderId, t.Sequence }).IsUnique();
        builder.HasIndex(t => t.TicketEventId);
    }
}

public class GateAccessConfiguration : IEntityTypeConfiguration<GateAccess>
{
    public void Configure(EntityTypeBuilder<GateAccess> builder)
    {
        builder.ToTable("GateAccesses");
        builder.Property(g => g.Name).HasMaxLength(120).IsRequired();
        builder.Property(g => g.Code).HasMaxLength(12).IsRequired();
        builder.HasOne<TicketEvent>()
            .WithMany()
            .HasForeignKey(g => g.TicketEventId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(g => g.Code).IsUnique();
        builder.HasIndex(g => g.TicketEventId);
    }
}

public class DiscountCouponConfiguration : IEntityTypeConfiguration<DiscountCoupon>
{
    public void Configure(EntityTypeBuilder<DiscountCoupon> builder)
    {
        builder.ToTable("DiscountCoupons");
        builder.Property(c => c.Code).HasMaxLength(50).IsRequired();
        builder.Property(c => c.DiscountType).HasMaxLength(20).IsRequired();
        builder.Property(c => c.DiscountValue).HasPrecision(10, 2);
        builder.HasOne<TicketEvent>()
            .WithMany()
            .HasForeignKey(c => c.TicketEventId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(c => new { c.TicketEventId, c.Code }).IsUnique();
    }
}

public class AdminPaymentLinkConfiguration : IEntityTypeConfiguration<AdminPaymentLink>
{
    public void Configure(EntityTypeBuilder<AdminPaymentLink> builder)
    {
        builder.ToTable("AdminPaymentLinks");
        builder.Property(l => l.Description).HasMaxLength(1000).IsRequired();
        builder.Property(l => l.Amount).HasPrecision(12, 2);
        builder.Property(l => l.CustomerName).HasMaxLength(120);
        builder.Property(l => l.Note).HasMaxLength(2000);
        builder.Property(l => l.Status).HasMaxLength(20).IsRequired();
        builder.Property(l => l.TransactionId).HasMaxLength(100);
        builder.Property(l => l.CheckoutUrl).HasMaxLength(1000).IsRequired();
        builder.Property(l => l.PaidVia).HasMaxLength(20);
        builder.Property(l => l.PaymentMethod).HasMaxLength(40);
        builder.Property(l => l.ReceiptUrl).HasMaxLength(1000);
        builder.HasIndex(l => l.CreatedAt);
    }
}
