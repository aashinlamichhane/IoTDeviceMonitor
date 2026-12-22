namespace IoTDeviceMonitor.Models;

// A network camera, e.g. CCTV
public class Camera : Device
{
    public string Resolution { get; set; }

    public Camera(string id, string name, string ipAddress, string resolution)
        : base(id, name, ipAddress)
    {
        Resolution = resolution;
    }

    public override DeviceType GetDeviceType()
    {
        return DeviceType.Camera;
    }

    public override string GetDetails()
    {
        return base.GetDetails() + $" Resolution: {Resolution}";
    }
}