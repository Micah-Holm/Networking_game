namespace GameLibrary;

public class Flags
{
    public bool ValidUsername { get; set; }
    public bool InGame { get; set; }
    public bool UsersTurn { get; set; }

    public Flags(bool validUsername, bool inGame, bool usersTurn)
    {
        ValidUsername = validUsername;
        InGame = inGame;
        UsersTurn = usersTurn;
    }
}
public class Data
{
    public string Message { get; set; }
    public string Username { get; set; }
    public string Move { get; set; }
    public Board? Board { get; set; }

    public Data(string message, string username, string move, Board? board) 
    {
        Message = message;
        Username = username;
        Move = move;
        Board = board;
    }
}
public class GameMessage
{
    public Flags Flags {  get; set; }
    public Data Data { get; set; }

    public GameMessage(bool validUsername, bool inGame, bool usersTurn, string message, string username, string move, Board? board)
    {
        Flags = new Flags(validUsername, inGame, usersTurn);
        Data = new Data(message, username, move, board);
    }
}