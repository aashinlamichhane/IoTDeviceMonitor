using IoTDeviceMonitor.Interfaces;

namespace IoTDeviceMonitor.Utilities;

// ingleton pattern:the whole app shares one logger, so every class
//writes to the same logs.txt in the same format.
public class FileLogger : ILogger
{
    private static FileLogger? _instance;
    private readonly string _logFilePath;

    //Private so no other class can create a second logger with 'new'
    private FileLogger()
    {
        //Visual Studio runs the app from bin/Debug/net10.0, so go up
        //three folders to reach the project's Data folder.
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data");
        Directory.CreateDirectory(dataFolder);
        _logFilePath = Path.Combine(dataFolder, "logs.txt");
    }

    public static FileLogger Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new FileLogger();
            }
            return _instance;
        }
    }

    public void Log(string action, string details)
    {
        string line=$"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{action.ToUpper()}] {details}";
        try
        {
            File.AppendAllText(_logFilePath, line + Environment.NewLine);
        }
        catch (IOException ex)
        {
            // Logging should never crash the app, so just warn the user
            Console.WriteLine($"Warning: could not write to log file ({ex.Message})");
        }
    }
}