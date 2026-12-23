using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces;

//Contract for saving and loading devices (JsonDataStorage implements it)
public interface IDataStorage
{
    void Save(List<Device> devices);
    List<Device> Load();
}