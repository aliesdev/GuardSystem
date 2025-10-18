using GS.Domain.Entities;

namespace GS.Application.IService;

public interface IGuestService
{
    Task<Guest> RegisterGuestAsync(Guest guest);
    Task<Guest?> GetGuestByIdAsync(Guid id);
    Task<IEnumerable<Guest>> GetAllGuestsAsync();
    Task UpdateGuestAsync(Guest guest);
    Task DeleteGuestAsync(Guid id);
}