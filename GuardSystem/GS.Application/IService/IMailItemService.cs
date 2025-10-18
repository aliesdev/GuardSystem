namespace GS.Application.IService;

public interface IMailItemService
{
    Task<MailItem> RegisterMailAsync(MailItem mail);
    Task<MailItem?> GetMailByIdAsync(Guid id);
    Task<IEnumerable<MailItem>> GetMailsByRecipientAsync(string recipient);
    Task<IEnumerable<MailItem>> GetAllMailsAsync();
    Task CollectMailAsync(Guid mailId);
}