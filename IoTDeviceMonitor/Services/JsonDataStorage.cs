using System.Text.Json;
using System.Text.Json.Serialization;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

//Saves and loads all devices to or from a JSON file using System.Text.Json
public class JsonDataStorage : IDataStorage
{
    private readonly string _filePath;
    private readonly ILogger _logger;
    private readonly JsonSerializerOptions _options;

    public JsonDataStorage(string filePath, ILogger logger)
    {
        _filePath = filePath;
        _logger = logger;

        //WriteIndented makes the file readable, and the enum converter
        //saves statuses as "Online" instead of 0
        _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        _options.Converters.Add(new JsonStringEnumConverter());
    }

    public void Save(List<Device> devices)
    {
        try
        {
            string json = JsonSerializer.Serialize(devices, _options);
            File.WriteAllText(_filePath, json);
        }
        catch (IOException ex)
        {
            //Log it, then pass the error up so the menu can tell the user
            _logger.Log("ERROR", $"Could not save data file: {ex.Message}");
            throw;
        }
    }

    public List<Device> Load()
    {
        try
        {
            string json = File.ReadAllText(_filePath);
            List<Device>? devices = JsonSerializer.Deserialize<List<Device>>(json, _options);

            if (devices == null)
            {
                return new List<Device>();
            }
            return devices;
        }
        catch (FileNotFoundException)
        {
            //Normal on the very first run - nothing has been saved yet
            _logger.Log("LOAD", "No data file found, starting with no devices");
            return new List<Device>();
        }
        catch (JsonException ex)
        {
            _logger.Log("ERROR", $"Data file is corrupted: {ex.Message}");
            Console.WriteLine("Warning: data.json is corrupted, starting with no devices.");
            return new List<Device>();
        }
        catch (IOException ex)
        {
            _logger.Log("ERROR", $"Could not read data file: {ex.Message}");
            Console.WriteLine("Warning: could not read data.json, starting with no devices.");
            return new List<Device>();
        }
    }
}