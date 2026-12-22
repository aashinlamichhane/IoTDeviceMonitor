namespace IoTDeviceMonitor.Models;

// A network router
public class Router : Device
{
    public int NumberOfPorts { get; set; }

    public Router(string id, string name, string ipAddress, int numberOfPorts)
        : base(id, name, ipAddress)
    {
        NumberOfPorts = numberOfPorts;
    }

    public override DeviceType GetDeviceType()
    {
        return DeviceType.Router;
    }

    public override string GetDetails()
    {
        return base.GetDetails() + $" Ports: {NumberOfPorts}";
    }
}