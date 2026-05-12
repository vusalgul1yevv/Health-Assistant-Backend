using InstaUp.Domain.Entities;

namespace InstaUp.Application.Services
{
    public interface ICurrentSellerService
    {
        Task<Seller> GetCurrentSellerAsync(CancellationToken cancellationToken = default);
        Task<Seller> GetOrCreateCurrentSellerAsync(CancellationToken cancellationToken = default);
        Task<Seller?> GetCurrentSellerOrNullAsync(CancellationToken cancellationToken = default);
    }
}
