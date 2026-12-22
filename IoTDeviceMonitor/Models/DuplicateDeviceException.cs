namespace IoTDeviceMonitor.Models;

// Thrown when a device with the same ID or IP address already exists
public class DuplicateDeviceException : Exception
{
    public DuplicateDeviceException(string message) : base(message)
    {
    }
}