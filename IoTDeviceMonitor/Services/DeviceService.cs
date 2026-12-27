using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Utilities;

namespace IoTDeviceMonitor.Services;

// Main logic of the app. The menu calls these methods, and this class uses the
// repository, storage and logger passed into its constructor.
// It is also the subject in the Observer pattern: observers are told about status changes.
public class DeviceService
{
    private readonly IRepository<Device> _repository;
    private readonly IDataStorage _storage;
    private readonly ILogger _logger;
    private readonly List<IDeviceObserver> _observers = new List<IDeviceObserver>();

    public DeviceService(IRepository<Device> repository, IDataStorage storage, ILogger logger)
    {
        _repository = repository;
        _storage = storage;
        _logger = logger;
    }

    public void Subscribe(IDeviceObserver observer)
    {
        _observers.Add(observer);
    }

    private void NotifyObservers(Device device, DeviceStatus oldStatus, DeviceStatus newStatus)
    {
        foreach (IDeviceObserver observer in _observers)
        {
            observer.OnStatusChanged(device, oldStatus, newStatus);
        }
    }

    public void LoadData()
    {
        List<Device> devices = _storage.Load();

        foreach (Device device in devices)
        {
            // Skip repeated IDs in case data.json was edited by hand
            if (!_repository.Exists(device.Id))
            {
                _repository.Add(device);
            }
        }

        _logger.Log("LOAD", $"Loaded {devices.Count} devices from file");
    }

    public void SaveData()
    {
        _storage.Save(_repository.GetAll());
    }

    public Device AddDevice(DeviceType type, string id, string name, string ipAddress, string extraInfo)
    {
        // IDs are stored in capitals so "s001" and "S001" count as the same device
        id = id.Trim().ToUpper();
        ipAddress = ipAddress.Trim();

        bool ipValid = InputValidator.IsValidIpAddress(ipAddress);
        bool idExists = _repository.Exists(id);

        bool ipInUse = false;
        foreach (Device existing in _repository.GetAll())
        {
            if (existing.IpAddress == ipAddress)
            {
                ipInUse = true;
            }
        }

        if (!ipValid)
        {
            throw new InvalidIpAddressException($"'{ipAddress}' is not a valid IP address.");
        }
        if (idExists)
        {
            throw new DuplicateDeviceException($"A device with ID {id} already exists.");
        }
        if (ipInUse)
        {
            throw new DuplicateDeviceException($"IP address {ipAddress} is already used by another device.");
        }

        Device device = DeviceFactory.CreateDevice(type, id, name.Trim(), ipAddress, extraInfo.Trim());
        _repository.Add(device);
        SaveData();
        _logger.Log("ADD", $"Added device {id}");
        return device;
    }

    public void UpdateDeviceStatus(string id, DeviceStatus newStatus)
    {
        id = id.Trim().ToUpper();
        Device? device = _repository.GetById(id);

        if (device == null)
        {
            throw new DeviceNotFoundException($"No device found with ID {id}.");
        }

        DeviceStatus oldStatus = device.Status;

        // Nothing to save, log or alert if the status is the same as before
        if (oldStatus == newStatus)
        {
            _logger.Log("UPDATE", $"{id} is already {newStatus}, no change made");
            return;
        }

        device.UpdateStatus(newStatus);
        SaveData();
        _logger.Log("UPDATE", $"Changed {id} from {oldStatus} to {newStatus}");
        NotifyObservers(device, oldStatus, newStatus);
    }

    public void RemoveDevice(string id)
    {
        id = id.Trim().ToUpper();

        if (!_repository.Remove(id))
        {
            throw new DeviceNotFoundException($"No device found with ID {id}.");
        }

        SaveData();
        _logger.Log("DELETE", $"Removed device {id}");
    }

    public List<Device> GetAllDevices()
    {
        return _repository.GetAll();
    }

    public Device FindById(string id)
    {
        id = id.Trim().ToUpper();

        // Binary search needs the list sorted by ID with the same comparison BinarySearchById uses
        List<Device> sortedDevices = _repository.GetAll();
        sortedDevices.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

        Device? device = SearchAlgorithms.BinarySearchById(sortedDevices, id);

        if (device == null)
        {
            _logger.Log("SEARCH", $"No device found with ID {id}");
            throw new DeviceNotFoundException($"No device found with ID {id}.");
        }

        _logger.Log("SEARCH", $"Found device {id} by ID");
        return device;
    }

    public List<Device> SearchByName(string searchTerm)
    {
        List<Device> results = SearchAlgorithms.LinearSearchByName(_repository.GetAll(), searchTerm.Trim());
        _logger.Log("SEARCH", $"Searched names for '{searchTerm.Trim()}', {results.Count} found");
        return results;
    }

    public List<Device> SortDevices(ISortStrategy strategy)
    {
        List<Device> sorted = strategy.Sort(_repository.GetAll());
        _logger.Log("SORT", $"Sorted devices using {strategy.Name}");
        return sorted;
    }
}