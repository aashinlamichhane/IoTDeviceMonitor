using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

//Creates the device health report as a CSV file that can be opened in Excel
public class ReportService
{
    private readonly ILogger _logger;

    public ReportService(ILogger logger)
    {
        _logger = logger;
    }

    public void ExportHealthReport(List<Device> devices, string filePath)
    {
        List<string> lines = new List<string>();
        lines.Add("Id,Name,Type,IpAddress,Status,LastUpdated");

        foreach (Device device in devices)
        {
            //Name goes in quotes in case it has a comma, and quotes inside it are doubled (CSV rule)
            string name = device.Name.Replace("\"", "\"\"");
            lines.Add($"{device.Id},\"{name}\",{device.GetDeviceType()},{device.IpAddress},{device.Status},{device.LastUpdated:yyyy-MM-dd HH:mm:ss}");
        }

        lines.Add("");
        lines.Add("Status,Count");

        Dictionary<DeviceStatus, int> summary=GetStatusSummary(devices);
        foreach (KeyValuePair<DeviceStatus, int> entry in summary)
        {
            lines.Add($"{entry.Key},{entry.Value}");
        }

        lines.Add($"Total,{devices.Count}");

        try
        {
            File.WriteAllLines(filePath, lines);
            _logger.Log("REPORT", $"Exported health report with {devices.Count} devices");
        }
        catch (IOException ex)
        {
            //Log it then pass the error up so the menu can tell the user
            _logger.Log("ERROR", $"Could not write report file: {ex.Message}");
            throw;
        }
    }

    public Dictionary<DeviceStatus, int> GetStatusSummary(List<Device> devices)
    {
        Dictionary<DeviceStatus, int> summary = new Dictionary<DeviceStatus, int>();

        // Start every status at 0 so a status with no devices still shows in the report
        foreach (DeviceStatus status in Enum.GetValues<DeviceStatus>())
        {
            summary[status] = 0;
        }

        foreach (Device device in devices)
        {
            summary[device.Status]++;
        }

        return summary;
    }
}