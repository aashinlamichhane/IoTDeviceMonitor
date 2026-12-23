using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces;

//Observer pattern:classes that implement this get notified by
//DeviceService whenever a device's status changes.
public interface IDeviceObserver
{
    void OnStatusChanged(Device device, DeviceStatus oldStatus, DeviceStatus newStatus);
} 