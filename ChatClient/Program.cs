
using System.ComponentModel;
using GameLibrary;
using Microsoft.VisualBasic;

namespace GameClient;

class Program
{
    private static string? Name { get; set; } = string.Empty;
    private static GameNetworkModel? Model { get; set; }
    
    static void Main()
    {
        var prog = new Program();
        prog.MainAsync();
    }

    public async void MainAsync()
    {
        Model = new GameNetworkModel();
        Model.Connect();
        Console.WriteLine($"Connected to {Model.IP}:{Model.PORT}");

        GameMessage? msg;
        do
        {
            Name = GetInput("Enter your name: ");
            Model.Username = Name;
            Model.Send();
            msg = Model.GetMessage();
            Console.WriteLine(msg!.Data.Message);
        } while (msg == null || !msg.Flags.ValidUsername);

        Model.Start();
        Model.PropertyChanged += PropertyChangedListener;
        Console.Write("Choose an opponent: ");

        await Task.Run(() => GetInputNonBlocking());
        while (true)
        {
            await Task.Delay(100);
        }
    }

    private static string GetInput(string prompt)
    {
        string? input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
        } while (string.IsNullOrWhiteSpace(input));

        return input;
    }

    private static void GetInputNonBlocking()
    {
        string tempMessage = string.Empty;
        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Model!.CurrentMessage = tempMessage;
                    Model!.Move = tempMessage;
                    Model.Send();
                    tempMessage = string.Empty;
                    Console.Write($"{Environment.NewLine}");
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (tempMessage.Length > 0)
                    {
                        tempMessage = tempMessage.Substring(0, tempMessage.Length - 1);
                    }
                }
                else
                {
                    tempMessage += key.KeyChar;
                    Console.Write(key.KeyChar);
                }

                Task.Delay(100).Wait();
            }
        }
    }

    private static void PropertyChangedListener(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is GameNetworkModel model)
        {
            if (e.PropertyName == "MessageBoard" && !string.IsNullOrEmpty(model.MessageBoard))
            {
                Console.Clear();
                Console.WriteLine($"{Environment.NewLine}{model.MessageBoard}");
                Console.Write($"{Environment.NewLine}Enter your message: ");
            }
        }
    }
}