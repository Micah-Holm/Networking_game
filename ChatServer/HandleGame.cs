using System.Net.Sockets;
using GameLibrary;

namespace GameServer;

internal class HandleGame
{
    private static List<HandleClient> InGameClients = [];
    private string client1Name;
    private string client2Name;
    private HandleClient client1;
    private HandleClient client2;
    private Board board;
    public HandleGame(string client1Name, string client2Name)
    {
        this.client1Name = client1Name;
        this.client2Name = client2Name;
        this.board = new Board();
        this.client1 = Program.ClientList[client1Name];
        this.client2 = Program.ClientList[client2Name];
    }
    public void StartGame()
    {
        var thread = new Thread(DoGame);
        thread.Start();
    }
    private void DoGame()
    {
        if (InGameClients.IndexOf(client1) == -1 && InGameClients.IndexOf(client2) == -1)
        {
            InGameClients.Add(client1);
            InGameClients.Add(client2);

            client1.inGame = true;
            client2.inGame = true;
            try
            {
                client1.clientSocket.WriteGameMessage(new GameMessage(true, true, true,
                    $"You have created a game with {client2Name}.", client2Name, "", board));
                client2.clientSocket.WriteGameMessage(new GameMessage(true, true, true, 
                    $"You joined {client1Name}.", client1Name, "", board));
                while (true)
                {
                    var msg = client1.clientSocket.ReadGameMessage();
                    if (board.gameOver())
                    {
                        break;
                    }
                    msg = client2.clientSocket.ReadGameMessage();
                    if (board.gameOver()) {
                        break;
                    }
                }
            }
            catch (Exception e) {
                Console.WriteLine(e);
            }
            InGameClients.Remove(client1);
            InGameClients.Remove(client2);
            client1.inGame = false;
            client2.inGame = false;
        }
    }
}
