using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks.Dataflow;
using GameLibrary;

namespace GameServer;

public static class Program
{
    internal static Dictionary<string, HandleClient> ClientList = new Dictionary<string, HandleClient>();
    
    public static void Main(string[] args)
    {
        var ServerSocket = new TcpListener(IPAddress.Any, 8888);
        ServerSocket.Start();
        Console.WriteLine("Server started on port 8888");
        while (true)
        {
            try
            {
                var ClientSocket = ServerSocket.AcceptTcpClient();
                GameMessage? JoinMessage = ClientSocket.ReadGameMessage();
                if (JoinMessage != null)
                {
                    var client = new HandleClient(ClientSocket, JoinMessage);
                    client.StartClient();
                }
                else
                {
                    Console.WriteLine("JSon Parsing Error");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Some client aborted connection: {e.Message}");
            }
        }
    }
}