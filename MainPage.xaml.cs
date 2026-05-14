using System.Collections.ObjectModel;

namespace SyncChat.Mobile;

public partial class MainPage : ContentPage
{
    private ChatService _chatService;
    private ObservableCollection<ChatMessage> _messages;
    private string? _nickname;

    public class ChatMessage
    {
        public string Text { get; set; } = "";
        public bool IsFromMe { get; set; }
    }

    public MainPage()
    {
        InitializeComponent();
        
        _chatService = new ChatService();
        _messages = new ObservableCollection<ChatMessage>();
        MessagesList.ItemsSource = _messages;
        
        _nickname = $"Phone_{new Random().Next(100, 999)}";
        
        ConnectToServer();
        
        _messages.CollectionChanged += (s, e) =>
        {
            if (_messages.Count > 0 && MessagesList != null)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Task.Delay(100);
                });
            }
        };
    }

    private async void ConnectToServer()
    {
        try
        {
            bool connected = await _chatService.ConnectAsync("45.132.18.237", 8888);
            
            if (connected)
            {
                AddMessage($"✓ Подключено как {_nickname}", true);
                await _chatService.SendMessageAsync(_nickname ?? "Аноним");
                _ = Task.Run(ReceiveMessages);
            }
            else
            {
                AddMessage("✗ Ошибка подключения к серверу", true);
            }
        }
        catch (Exception ex)
        {
            AddMessage($"✗ Ошибка: {ex.Message}", true);
        }
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        string text = MessageEntry.Text;
        if (string.IsNullOrWhiteSpace(text)) return;
        
        string fullMessage = $"[{_nickname}]: {text}";
        AddMessage(fullMessage, true);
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
                    MainThread.BeginInvokeOnMainThread(() => AddMessage(msg, false));
                }
            }
            catch
            {
                break;
            }
        }
    }

    private void AddMessage(string text, bool isFromMe)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _messages.Add(new ChatMessage { Text = text, IsFromMe = isFromMe });
        });
    }
}