using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace GameLibrary;

public class GameNetworkModel: INotifyPropertyChanged
{
    #region Properties and Fields

    public readonly string IP = Extensions.LocalIpAddress().ToString();
    public readonly int PORT = 8888;
    
    private TcpClient? _socket;
    
    private string _Username = string.Empty;
    public string Username
    {
        get => _Username;
        set => SetField<string>(out _Username, value);
    }

    private string _MessageBoard = string.Empty;

    public string MessageBoard
    {
        get => _MessageBoard;
        set => SetField<string>(out _MessageBoard, value);
    }

    private string _CurrentMessage = String.Empty;

    public string CurrentMessage
    {
        get => _CurrentMessage;
        set => SetField<string>(out _CurrentMessage, value);
    }

    private bool _InGame = false;

    public bool InGame
    {
        get => _InGame;
        set => SetField<bool>(out _InGame, value);
    }

    private bool _UsersTurn = false;

    public bool UsersTurn
    {
        get => _UsersTurn;
        set => SetField<bool>(out _UsersTurn, value);
    }

    private string _Move = string.Empty;

    public string Move
    {
        get => _Move;
        set => SetField<string>(out _Move, value);
    }

    #endregion

    #region Methods

    public void Connect()
    {
        _socket = new TcpClient();
        _socket.Connect(IP, PORT);
    }
    public void Start()
    {
        var thread = new Thread(ListenForMessages);
        thread.Start();
    }
    public void Send()
    {
        if (_socket != null)
        {
            GameMessage msg = new GameMessage(true, InGame, UsersTurn,  CurrentMessage, Username, Move, null);
            _socket.WriteGameMessage(msg);
        }
    }

    private void ListenForMessages()
    {
        while (_socket != null)
        {
            GameMessage? msg = _socket.ReadGameMessage();
            if (msg != null)
            {
                MessageBoard += $"{msg.Data.Message}";
                Console.WriteLine($"{msg.Data.Message}: ");
                if (msg.Data.Board != null)
                {
                    msg.Data.Board.printBoard();
                }
            }
        }
    }

    public GameMessage? GetMessage() 
    {
        if (_socket != null)
        {
            GameMessage? msg = _socket.ReadGameMessage();
            if (msg != null)
            {
                return msg;
            }
        }
        else
        {
            Console.WriteLine("Json Parsing Error or Connection Error");
        }
        return null;
    }
    
    #endregion
    
    #region INPC
    
    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(out T field, T value, [CallerMemberName] string propertyName = "")
    {
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
    
    #endregion
}