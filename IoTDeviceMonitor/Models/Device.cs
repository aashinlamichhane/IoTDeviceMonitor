using System.Diagnostics.Metrics;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.Models;

// Base class for all devices. Abstract because we only ever create a
// specific type (Sensor, Camera or Router).
// The JsonDerivedType attributes add a "$type" field to data.json so each
// device is loaded back as the right subclass.
[JsonPolymorphic(TypeDiscriminatorPropertyName="$type")]
[JsonDerivedType(typeof(Sensor),"sensor")]
[JsonDerivedType(typeof(Camera),"camera")]
[JsonDerivedType(typeof(Router),"router")]
public abstract class Device
{
    public string Id{get; set;}
    public string Name{get; set;}
    public string IpAddress{get; set;}

    // Private set so status can only change through UpdateStatus().
    // JsonInclude still lets the JSON loader set it.
    [JsonInclude]
    public DeviceStatus Status {get; private set;}

    [JsonInclude]
    public DateTime LastUpdated {get; private set;}

    protected Device(string id, string name, string ipAddress)
    {
        Id = id;
        Name = name;
        IpAddress = ipAddress;
        Status = DeviceStatus.Online;
        LastUpdated = DateTime.Now;
    }

    public void UpdateStatus(DeviceStatus newStatus)
    {
        Status = newStatus;
        LastUpdated = DateTime.Now;
    }

    public abstract DeviceType GetDeviceType();

    public virtual string GetDetails()
    {
        return $"{Id,-8} {Name,-20} {IpAddress,-16} {Status,-12} {GetDeviceType(),-8}";
    }
}