namespace DewProvision.Portal.Services;

public interface IGraphDeviceService
{
    Task<IReadOnlyList<GraphDeviceModel>> GetDevicesAsync();

    Task<IReadOnlyList<GraphDeviceModel>> GetUserDevicesAsync(string userId);
}
