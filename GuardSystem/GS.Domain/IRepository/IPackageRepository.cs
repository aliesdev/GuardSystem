using GS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GS.Domain.IRepository
{
    public interface IPackageRepository
    {
        Task<Package> AddAsync(Package package);
        Task<Package?> GetByIdAsync(Guid id);
        Task<IEnumerable<Package>> GetByRecipientAsync(string recipient);
        Task<IEnumerable<Package>> GetAllAsync();
        Task UpdateAsync(Package package);
        Task DeleteAsync(Guid id);
    }
}
