using DotAndGame.Graphics;
using DotAndGame.Shared;
using DotAndGame.Services;
using Microsoft.Maui.Graphics;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace DotAndGame;

public partial class MainPage : ContentPage
{
    private readonly TcpChatClient _client = new();
    private readonly GameFieldDrawable _gameField = new();
    public ObservableCollection<Player> Players { get; }
        = new();

    public MainPage()
    {
        InitializeComponent();

        // 玩家列表绑定
        PlayersCollectionView.ItemsSource = Players;
        GameGraphicsView.Drawable = _gameField;

        _client.PlayersReceived += OnPlayersReceived;
        _client.Disconnected += OnDisconnected;
        _client.PointAdded += OnPointAdded;
        _client.GameStateReceived += OnGameStateReceived;
        _client.ErrorReceived += OnErrorReceived;
    }

    private async void ConnectButton_Clicked(
        object sender,
        EventArgs e)
    {
        string userName =
            UserNameEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userName))
        {
            await DisplayAlert(
                "Ошибка",
                "Введите имя пользователя",
                "ОК");

            return;
        }

        ConnectButton.IsEnabled = false;

        try
        {
            await _client.ConnectAsync(
                "127.0.0.1",
                8888,
                userName);

            LoginLayout.IsVisible = false;
            GameLayout.IsVisible = true;
        }
        catch (Exception ex)
        {
            ConnectButton.IsEnabled = true;

            await DisplayAlert(
                "Ошибка подключения",
                ex.Message,
                "ОК");
        }
    }

    /// <summary>
    /// Вызывается при потере соединения с сервером.
    /// </summary>
    private void OnDisconnected()
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            _client.Dispose();

            GameLayout.IsVisible = false;
            LoginLayout.IsVisible = true;
            ConnectButton.IsEnabled = true;

            string? reason = _refusalReason;
            _refusalReason = null;

            await DisplayAlert(
                reason is null ? "Соединение потеряно" : "Отказ",
                reason ?? "Сервер недоступен. Попробуйте подключиться снова.",
                "ОК");
        });
    }

    ///// <summary>
    ///// 发送点击坐标给服务器。
    ///// </summary>
    //public async Task SendPointAsync(float x, float y)
    //{
    //    var message = new GameMessage
    //    {
    //        Type = "PlacePoint",
    //        X = x,
    //        Y = y
    //    };

    //    string json = JsonSerializer.Serialize(message);

    //    await _writer!.WriteLineAsync(json);
    //}

    /// <summary>
    /// 收到服务器下发的玩家列表，刷新 UI。
    /// </summary>
    private void OnPlayersReceived(List<Player> players)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Players.Clear();

            foreach (Player player in players)
            {
                Players.Add(player);
            }
        });
    }

    /// <summary>
    /// 收到新点，画到场上并重绘。
    /// </summary>
    private void OnPointAdded(GamePoint point)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            _gameField.Points.Add(point);

            GameGraphicsView.Invalidate();   // 触发 Draw 重新绘制
        });
    }
    /// <summary>
    /// 点击游戏场地。（第 5 部分实现具体逻辑）
    /// </summary>
    private async void GameGraphicsView_StartInteraction(
    object sender,
    TouchEventArgs e)
    {
        if (e.Touches.Length == 0)
        {
            return;
        }

        PointF touch = e.Touches[0];

        if (GameGraphicsView.Width <= 0 ||
            GameGraphicsView.Height <= 0)
        {
            return;
        }

        // 屏幕坐标 → 相对坐标 (0~1)
        float x = (float)(touch.X / GameGraphicsView.Width);
        float y = (float)(touch.Y / GameGraphicsView.Height);

        if (x < 0 || x > 1 || y < 0 || y > 1)
        {
            return;
        }

        // 关键：只发坐标，不在本地画点
        await _client.SendPointAsync(x, y);
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _client.Dispose();
    }
    /// <summary>
    /// 用服务器的完整状态整体替换本地玩家和点。
    /// </summary>
    private void OnGameStateReceived(
        List<Player> players,
        List<GamePoint> points)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Players.Clear();
            foreach (Player player in players)
            {
                Players.Add(player);
            }

            _gameField.Points.Clear();
            foreach (GamePoint point in points)
            {
                _gameField.Points.Add(point);
            }

            GameGraphicsView.Invalidate();
        });
    }
    private string? _refusalReason;

    private void OnErrorReceived(string message)
    {
        _refusalReason = message;
    }
}