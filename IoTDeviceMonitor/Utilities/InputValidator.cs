namespace IoTDeviceMonitor.Utilities;

//Static helper methods for checking user input before it is used
public static class InputValidator
{
    //A valid IPv4 address is four numbers from 0 to 255 like 192.168.1.10
    public static bool IsValidIpAddress(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            return false;
        }
        string[] parts = ip.Split('.');
        if (parts.Length != 4)
        {
            return false;
        }
        foreach (string part in parts)
        {
            if (part.Length == 0 || part.Length > 3)
            {
                return false;
            }

            //Every character must be a digit (rejects things like "1a" or "-5")
            foreach (char c in part)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }

            if (int.Parse(part) > 255)
            {
                return false;
            }
        }

        return true;
    }

    public static bool IsNotEmpty(string input)
    {
        return !string.IsNullOrWhiteSpace(input);
    }

    //Used for the router's number of ports and for menu choices
    public static bool TryParsePositiveInt(string input, out int value)
    {
        return int.TryParse(input, out value) && value > 0;
    }
}