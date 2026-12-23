namespace IoTDeviceMonitor.Interfaces;

//Contract for recording actions (add, update, delete, search, errors)
public interface ILogger
{
    void Log(string action, string details);
}