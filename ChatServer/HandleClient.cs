using System.Net.Sockets;
using System.Runtime.InteropServices.Java;
using System.Threading.Channels;
using GameLibrary;

namespace GameServer;

internal class HandleClient
{
    public TcpClient clientSocket;
    private GameMessage joinMessage;
    private string? clientName;
    private bool Connected = true;
    public bool inGame = false;
    
    public HandleClient(TcpClient clientSocket, GameMessage joinMessage)
    {
        this.clientSocket = clientSocket;
        this.joinMessage = joinMessage;
    }

    public void StartClient()
    {
        var thread = new Thread(DoLobby);
        thread.Start();
    }

    private void DoLobby()
    {
        var msg = joinMessage;
        if (!Program.ClientList.ContainsKey(msg.Data.Username))
        {
            Program.ClientList.Add(msg.Data.Username, this);
            clientSocket.WriteGameMessage(new GameMessage(true, false, false, 
                $"{msg.Data.Username} is valid", "System", "", null));
            clientName = msg.Data.Username;
        }
        else
        {
            clientSocket.WriteGameMessage(new GameMessage(false, false, false, "Username Taken", "System", "", null));
        }
        while (clientName == null) {
            msg = clientSocket.ReadGameMessage();
            if (msg != null)
            {
                if (!Program.ClientList.ContainsKey(msg.Data.Username))
                {
                    Program.ClientList.Add(msg.Data.Username, this);
                    clientSocket.WriteGameMessage(new GameMessage(true, false, false,
                        $"{msg.Data.Username} is valid", "System", "", null));
                    clientName = msg.Data.Username;
                }
                else
                {
                    clientSocket.WriteGameMessage(new GameMessage(false, false, false, "Invalid Username", "System", "", null));
                }
            }
        }
        while (Connected)
        {
            while (!inGame)
            {
                try
                {
                    msg = clientSocket.ReadGameMessage();
                    if (msg != null)
                    {
                        if (msg.Data.Message != clientName && Program.ClientList.ContainsKey(msg.Data.Message))
                        {
                            var opponent = msg.Data.Message;
                            if (!Program.ClientList[opponent].inGame)
                            {
                                var game = new HandleGame(clientName, opponent);
                                game.StartGame();
                            }
                        }
                        else
                        {
                            clientSocket.WriteGameMessage(new GameMessage(false, false, false,
                                "Invalid opponent", clientName, "", null));
                        }
                    }
                    else
                    {
                        Console.WriteLine($"{clientName} did not get a message because it was ill formed.");
                    }
                }
                catch (Exception ex)
                {
                    if (ex.InnerException is SocketException) {
                        Connected = false;
                        Program.ClientList.Remove(clientName);
                        break;
                    }
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    break;
                }
            }
        }
    }
}