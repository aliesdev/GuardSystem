namespace GS.Application.IService;

public interface IVisitService
{
    Task<Visit> ScheduleVisitAsync(Visit visit);
    Task<Visit?> GetVisitByIdAsync(Guid id);
    Task<IEnumerable<Visit>> GetVisitsByGuestIdAsync(Guid guestId);
    Task<IEnumerable<Visit>> GetAllVisitsAsync();
    Task CheckInAsync(Guid visitId);
    Task CheckOutAsync(Guid visitId);
}