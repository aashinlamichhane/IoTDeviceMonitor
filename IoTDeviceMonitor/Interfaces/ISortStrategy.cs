using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces;

//Strategy pattern:each sorting algorithm implements this, so the
//menu can switch between them without DeviceService changing.
public interface ISortStrategy
{
    string Name { get; }
    List<Device> Sort(List<Device> devices);
}