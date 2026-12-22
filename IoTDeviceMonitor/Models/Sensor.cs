namespace IoTDeviceMonitor.Models;
// A sensor device, e.g. temperature or humidity
public class Sensor : Device
{
    public string MeasurementType { get; set; }

    public Sensor(string id, string name, string ipAddress, string measurementType)
        : base(id, name, ipAddress)
    {
        MeasurementType = measurementType;
    }

    public override DeviceType GetDeviceType()
    {
        return DeviceType.Sensor;
    }

    // Adds the sensor-specific info to the base details
    public override string GetDetails()
    {
        return base.GetDetails() + $" Measures: {MeasurementType}";
    }
}