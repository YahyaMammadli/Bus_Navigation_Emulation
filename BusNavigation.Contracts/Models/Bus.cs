
namespace BusNavigation.Contracts.Models;

public class Bus
{
    public string BusNumber { get; set; } = string.Empty;

    public int X { get; set; }
    public int Y { get; set; }




    public Bus(string busNumber, int x, int y)
    {
        BusNumber = busNumber;
        X = x;
        Y = y;

    }

    public Bus() { }


}
