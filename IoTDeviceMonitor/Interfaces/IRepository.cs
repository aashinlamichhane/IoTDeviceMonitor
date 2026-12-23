namespace IoTDeviceMonitor.Interfaces;

// Generic contract for storing and retrieving items by ID.
// T is the type of item, in this app it's Device.
public interface IRepository<T>
{
    void Add(T item);
    bool Remove(string id);
    T? GetById(string id);
    List<T> GetAll();
    bool Exists(string id);
}
