using System.Net.Sockets;
using System.Net;
using System.Text.Json;
using System.Text;
using BusNavigation.Contracts.Models;


namespace BusNavigation.Server;

public class Program
{

    static void Main(string[] args)
    {

        UdpClient server = new UdpClient(5_001);

        IPEndPoint remoteEp = new IPEndPoint(IPAddress.Parse("0.0.0.0"), 0);

          


        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write("╔══════════════════════════════════════════════════════════╗\n");
        Console.Write("║           BUS TRACKER SERVER - UDP PORT 5001             ║\n");
        Console.Write("╠══════════════════════════════════════════════════════════╣\n");
        Console.Write("║                                                          ║\n");
        Console.Write("║  Waiting for buses...                                    ║\n");
        Console.Write("║                                                          ║\n");
        Console.Write("║  Legend:                                                 ║\n");
        Console.Write("║                                                          ║\n");
        Console.Write("║    • '.' - trail (past positions)                         ║\n");
        Console.Write("║    • Number of Buses - current bus position               ║\n");
        Console.Write("║                                                          ║\n");
        Console.Write("║  Active buses will appear on the map above.              ║\n");
        Console.Write("║                                                          ║\n");
        Console.Write("║  Press Ctrl+C to stop server.                            ║\n");
        Console.Write("║                                                          ║\n");
        Console.Write("╚══════════════════════════════════════════════════════════╝\n");
        Console.ResetColor();
        Console.Write("\n");
        Console.Write("\n");


        var buses = new Dictionary<string, Queue<Point>>();

        var lastSeen = new Dictionary<string, DateTime>();
        double timeoutSeconds = 4.0;


        Console.CursorVisible = false;

        



        while (true)
        {
            byte[] data = server.Receive(ref remoteEp);

            

            var message = Encoding.UTF8.GetString(data, 0, data.Length);

            var Bus = JsonSerializer.Deserialize<Bus>(message);
            
            if (Bus == null) continue;

            string busNumber = Bus.BusNumber;

            if (string.IsNullOrEmpty(busNumber)) continue;


            lastSeen[busNumber] = DateTime.Now;

            if (!buses.ContainsKey(busNumber))
                buses[busNumber] = new Queue<Point>();

            var queue = buses[busNumber];
            queue.Enqueue(new Point(Bus.X, Bus.Y));

            if (queue.Count > 20)
                queue.Dequeue();


            var toRemove = lastSeen.Where(bus => (DateTime.Now - bus.Value).TotalSeconds > timeoutSeconds).Select(bus => bus.Key).ToList();

            foreach (var key in toRemove)
            {
                buses.Remove(key);
                lastSeen.Remove(key);
            }





            Console.Clear();





            foreach (var bus in buses)
            {




                

                string num = bus.Key;
                
                Queue<Point> q = bus.Value;
                
                var traces = q.ToList();

                if (traces.Count == 0) continue;


                for (int i = 0; i < traces.Count - 1; i++)
                {
                    var p = traces[i];

                    if (p.X >= 0 && p.X < Console.WindowWidth && p.Y >= 0 && p.Y < Console.WindowHeight)
                    {
                        Console.SetCursorPosition(p.X, p.Y);
                        Console.Write('.');
                    }
                }

                var last = traces[traces.Count - 1];

                if (last.X >= 0 && last.X < Console.WindowWidth && last.Y >= 0 && last.Y < Console.WindowHeight)
                {
                    Console.SetCursorPosition(last.X, last.Y);

                    Console.Write(num);
                }


            }














        }
    
    
    
    }





}