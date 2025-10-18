using GS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GS.Domain.IRepository
{
    public interface IMailItemRepository
    {
        Task<MailItem> AddAsync(MailItem mail);
        Task<MailItem?> GetByIdAsync(Guid id);
        Task<IEnumerable<MailItem>> GetByRecipientAsync(string recipient);
        Task<IEnumerable<MailItem>> GetAllAsync();
        Task UpdateAsync(MailItem mail);
        Task DeleteAsync(Guid id);
    }
}
