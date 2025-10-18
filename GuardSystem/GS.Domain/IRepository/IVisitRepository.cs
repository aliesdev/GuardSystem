using GS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GS.Domain.IRepository
{
    public interface IVisitRepository
    {
        Task<Visit> AddAsync(Visit visit);
        Task<Visit?> GetByIdAsync(Guid id);
        Task<IEnumerable<Visit>> GetByGuestIdAsync(Guid guestId);
        Task<IEnumerable<Visit>> GetAllAsync();
        Task UpdateAsync(Visit visit);
        Task DeleteAsync(Guid id);
    }
}
