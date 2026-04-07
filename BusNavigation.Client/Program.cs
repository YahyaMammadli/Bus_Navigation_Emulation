using System.Net.Sockets;
using System.Net;
using System.Text.Json;
using System.Text;
using BusNavigation.Contracts.Models;

namespace BusNavigation.Client;

public class Program
{
    static void Main(string[] args)
    {
        UdpClient client = new UdpClient();

        IPEndPoint destinationEp = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 5_001);

        Console.WriteLine("UDP Client is up and running");

        string nubmer = args[0];
        int Y = Int32.Parse(args[1]);

        int delay = Int32.Parse(args[2]);


        int X = 0;
        int MAX_X= Console.WindowWidth - 1;





        
        


        while (true)
        {
            var bus = new Bus(nubmer,X,Y);
            string json = JsonSerializer.Serialize(bus);
            byte[] data = Encoding.UTF8.GetBytes(json);
            client.Send(data, data.Length, destinationEp);

            X++;


            if(X > MAX_X) 
                X = 0;

            Thread.Sleep(delay);




        }








    }
}