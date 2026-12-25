using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Utilities;

//Factory pattern: creates the right Device subclass from a DeviceType, so
//the rest of the app never has to create Sensor, Camera or Router itself.
public static class DeviceFactory
{
    //extraInfo is the type-specific value: measurement type for a sensor,
    //resolution for a camera or number of ports for a router
    public static Device CreateDevice(DeviceType type, string id, string name, string ipAddress, string extraInfo)
    {
        switch (type)
        {
            case DeviceType.Sensor:
                return new Sensor(id, name, ipAddress, extraInfo);

            case DeviceType.Camera:
                return new Camera(id, name, ipAddress, extraInfo);

            case DeviceType.Router:
                if (!InputValidator.TryParsePositiveInt(extraInfo, out int ports))
                {
                    throw new ArgumentException("Number of ports must be a positive whole number.");
                }
                return new Router(id, name, ipAddress, ports);

            default:
                throw new ArgumentException($"Unknown device type: {type}");
        }
    }
}