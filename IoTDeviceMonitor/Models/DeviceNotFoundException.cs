namespace IoTDeviceMonitor.Models;

// Thrown when no device matches the given ID
public class DeviceNotFoundException : Exception
{
    public DeviceNotFoundException(string message) : base(message)
    {
    }
}