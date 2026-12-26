using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Utilities;

//Searches are written by hand instead of using LINQ so both algorithms can be shown
public static class SearchAlgorithms
{
    //Linear search checks every device in turn, so the list doesn't need to be sorted.
    //It returns a list because more than one device can match a name.
    public static List<Device> LinearSearchByName(List<Device> devices, string searchTerm)
    {
        List<Device> results= new List<Device>();

        foreach (Device device in devices)
        {
            if (device.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(device);
            }
        }

        return results;
    }

    //Binary search halves the range each time but only works if the list is sorted by Id
    public static Device? BinarySearchById(List<Device> sortedDevices, string id)
    {
        int low= 0;
        int high= sortedDevices.Count - 1;

        while (low <= high)
        {
            int mid = (low + high) / 2;
            int comparison = string.CompareOrdinal(sortedDevices[mid].Id, id);

            if (comparison == 0)
            {
                return sortedDevices[mid];
            }
            else if (comparison < 0)
            {
                low = mid + 1;
            }
            else
            {
                high = mid - 1;
            }
        }

        return null;
    }
}