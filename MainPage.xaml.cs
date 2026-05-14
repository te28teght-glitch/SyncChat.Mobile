using System.Collections.ObjectModel;

namespace SyncChat.Mobile;

public partial class MainPage : ContentPage
{
    private ChatService _chatService;
    private ObservableCollection<string> _messages;
    private string? _nickname;

    public MainPage()
    {
        InitializeComponent();
        _chatService = new ChatService();
        _messages = new ObservableCollection<string>();
        MessagesList.ItemsSource = _messages;
        
        _nickname = $"Phone_{new Random().Next(100, 999)}";
        
        ConnectToServer();
    }

    private async void ConnectToServer()
    {
        bool connected = await _chatService.ConnectAsync("45.132.18.237", 8888);
        
        if (connected)
        {
            AddMessage($"✓ Подключено как {_nickname}");
            await _chatService.SendMessageAsync(_nickname);
            _ = Task.Run(ReceiveMessages);
        }
        else
        {
            AddMessage("✗ Ошибка подключения к серверу");
        }
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        string text = MessageEntry.Text;
        if (string.IsNullOrWhiteSpace(text)) return;
        
        string fullMessage = $"[{_nickname}]: {text}";
        AddMessage(fullMessage);
        await _chatService.SendMessageAsync(fullMessage);
        MessageEntry.Text = "";
    }

    private async Task ReceiveMessages()
    {
        while (true)
        {
            try
            {
                string msg = await _chatService.ReceiveMessageAsync();
                if (!string.IsNullOrEmpty(msg))
                {
                    MainThread.BeginInvokeOnMainThread(() => AddMessage(msg));
                }
            }
            catch
            {
                break;
            }
        }
    }

    private void AddMessage(string text)
    {
        _messages.Add(text);
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (_messages.Count > 0)
                MessagesList.ScrollTo(_messages.Last());
        });
    }
}

