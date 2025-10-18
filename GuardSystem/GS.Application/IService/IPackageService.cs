namespace GS.Application.IService;

public interface IPackageService
{
    Task<Package> RegisterPackageAsync(Package package);
    Task<Package?> GetPackageByIdAsync(Guid id);
    Task<IEnumerable<Package>> GetPackagesByRecipientAsync(string recipient);
    Task<IEnumerable<Package>> GetAllPackagesAsync();
    Task CollectPackageAsync(Guid packageId);
}