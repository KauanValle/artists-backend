using ArtistPlatform.Application.Interfaces;
using ArtistPlatform.Application.Persistence;
using ArtistPlatform.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ArtistPlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IFeeService, FeeService>();
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IProposalService, ProposalService>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IFinancialService, FinancialService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<IEquipmentService, EquipmentService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IContractorService, ContractorService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<ISocialLinkService, SocialLinkService>();
        services.AddScoped<IEpkService, EpkService>();
        services.AddScoped<IShowPaymentService, ShowPaymentService>();
        services.AddScoped<ITaxaAdministrativaService, TaxaAdministrativaService>();
        services.AddScoped<IWithdrawalService, WithdrawalService>();
        services.AddScoped<IReferralService, ReferralService>();
        services.AddScoped<ITicketEventService, TicketEventService>();
        services.AddScoped<ITicketOrderService, TicketOrderService>();
        services.AddScoped<ITicketManagementService, TicketManagementService>();
        services.AddScoped<IAdminPaymentLinkService, AdminPaymentLinkService>();
        services.AddScoped<DiscountCouponService>();
        services.AddScoped<IDiscountCouponService>(sp => sp.GetRequiredService<DiscountCouponService>());
        return services;
    }
}
