using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

// Repository pattern:keeps all devices in memory and hides how they are
// stored from the rest of the app. A Dictionary keyed by ID gives fast
// lookups and makes duplicate IDs easy to spot.
public class DeviceRepository:IRepository<Device>
{
    private readonly Dictionary<string, Device> _devices = new Dictionary<string, Device>();

    public void Add(Device item)
    {
        _devices.Add(item.Id, item);
    }

    public bool Remove(string id)
    {
        return _devices.Remove(id);
    }

    public Device? GetById(string id)
    {
        if (_devices.ContainsKey(id))
        {
            return _devices[id];
        }
        return null;
    }

    public List<Device> GetAll()
    {
        return new List<Device>(_devices.Values);
    }

    public bool Exists(string id)
    {
        return _devices.ContainsKey(id);
    }
}