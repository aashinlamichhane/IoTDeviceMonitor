using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Utilities;

//Observer pattern: DeviceService calls this whenever a device's status changes,
//and it warns the user on screen if a device has gone offline
public class ConsoleAlertObserver : IDeviceObserver
{
    public void OnStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
    {
        if (newStatus == DeviceStatus.Offline)
        {
            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine($"ALERT: {device.Name} ({device.Id}) has gone offline (was {oldStatus}).");
            Console.ResetColor();
        }
    }
}