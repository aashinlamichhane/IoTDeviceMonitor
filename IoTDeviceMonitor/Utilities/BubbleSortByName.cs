using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Utilities;

//Strategy pattern: sorts devices A-Z by name using a bubble sort written by hand
public class BubbleSortByName : ISortStrategy
{
    public string Name
    {
        get { return "Bubble sort by name"; }
    }

    public List<Device> Sort(List<Device> devices)
    {
        //Sort a copy so the original list keeps its order
        List<Device> sorted = new List<Device>(devices);

        for (int i= 0; i < sorted.Count - 1; i++)
        {
            bool swapped = false;

            for (int j= 0; j < sorted.Count - 1 - i; j++)
            {
                if (string.Compare(sorted[j].Name, sorted[j + 1].Name, StringComparison.OrdinalIgnoreCase) > 0)
                {
                    Device temp= sorted[j];
                    sorted[j]= sorted[j + 1];
                    sorted[j + 1]= temp;
                    swapped= true;
                }
            }

            //If nothing moved on this pass, the list is already sorted
            if (!swapped)
            {
                break;
            }
        }

        return sorted;
    }
}