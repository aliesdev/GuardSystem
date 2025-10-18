using GS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GS.Domain.IRepository
{
    public interface IGuestRepository
    {
        Task<Guest> AddAsync(Guest guest);
        Task<Guest?> GetByIdAsync(Guid id);
        Task<IEnumerable<Guest>> GetAllAsync();
        Task UpdateAsync(Guest guest);
        Task DeleteAsync(Guid id);
    }
}
