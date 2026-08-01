using Microsoft.Graph;

namespace DewProvision.Portal.Services;

public sealed class GraphDeviceService : IGraphDeviceService
{
    private readonly GraphServiceClient _graphClient;


    public GraphDeviceService(GraphServiceClient graphClient)
    {
        _graphClient = graphClient;
    }


    public async Task<IReadOnlyList<GraphDeviceModel>> GetDevicesAsync()
    {
        var results = new List<GraphDeviceModel>();

        var response =
            await _graphClient.DeviceManagement.ManagedDevices.GetAsync();


        if(response?.Value == null)
            return results;


        foreach(var device in response.Value)
        {
            results.Add(MapDevice(device));
        }


        return results
            .OrderBy(x => x.DisplayName)
            .ToList();
    }



    public async Task<IReadOnlyList<GraphDeviceModel>> GetUserDevicesAsync(string userPrincipalName)
    {
        var results = new List<GraphDeviceModel>();

        var response =
            await _graphClient.DeviceManagement.ManagedDevices.GetAsync();


        if(response?.Value == null)
            return results;


        foreach(var device in response.Value)
        {
            if(!string.Equals(device.UserPrincipalName, userPrincipalName, StringComparison.OrdinalIgnoreCase))
                continue;


            results.Add(MapDevice(device));
        }


        return results
            .OrderBy(x => x.DisplayName)
            .ToList();
    }



    private static GraphDeviceModel MapDevice(
        Microsoft.Graph.Models.ManagedDevice device)
    {
        return new GraphDeviceModel
        {
            Id = device.Id ?? string.Empty,

            DisplayName =
                device.DeviceName ?? "Unknown",

            OperatingSystem =
                device.OperatingSystem ?? "Unknown",

            OSVersion =
                device.OsVersion ?? "Unknown",

            Manufacturer =
                device.Manufacturer ?? "Unknown",

            Model =
                device.Model ?? "Unknown",

            SerialNumber =
                device.SerialNumber ?? "Unknown",

            ComplianceState =
                device.ComplianceState?.ToString()
                ?? "Unknown",

            EnrollmentType =
                device.DeviceEnrollmentType?.ToString()
                ?? "Unknown",

            LastCheckIn =
                device.LastSyncDateTime
        };
    }
}

