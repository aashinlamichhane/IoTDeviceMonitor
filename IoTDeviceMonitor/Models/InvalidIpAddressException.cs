namespace IoTDeviceMonitor.Models;

// Thrown when an IP address is not in a valid IPv4 format
public class InvalidIpAddressException : Exception
{
    public InvalidIpAddressException(string message) : base(message)
    {
    }
}