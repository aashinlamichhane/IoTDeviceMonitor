using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Utilities;

//Strategy pattern: sorts devices by status using LINQ's built-in sorting
public class LinqSortByStatus : ISortStrategy
{
    public string Name
    {
        get {return "LINQ sort by status";}
    }

    public List<Device> Sort(List<Device> devices)
    {
        //Status follows the enum order (Online, Offline, Maintenance), then names A-Z within each status
        return devices.OrderBy(d => d.Status).ThenBy(d => d.Name).ToList();
    }
}