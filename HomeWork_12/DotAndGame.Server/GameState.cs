using DotAndGame.Shared;

namespace DotAndGame.Server;

/// <summary>
/// 管理游戏状态（玩家和点）。不依赖 TCP，可被服务器和单元测试共用。
/// </summary>
public sealed class GameState
{
    // 调色板：同时在线玩家颜色必须互不相同
    private static readonly string[] Palette =
    {
        "#E74C3C", // 红色
        "#3498DB", // 蓝色
        "#2ECC71", // 绿色
        "#9B59B6", // 紫色
        "#F39C12", // 橙色
        "#1ABC9C"  // 青绿色
    };

    private readonly object _sync = new();
    private readonly List<Player> _players = new();
    private readonly List<GamePoint> _points = new();

    /// <summary>
    /// 添加玩家并分配一个未被占用的颜色。
    /// 返回 null 表示调色板已耗尽（无可用颜色）。
    /// </summary>
    public Player? AddPlayer(string name)
    {
        lock (_sync)
        {
            // 找一个当前没有被任何玩家使用的颜色
            string? color = Palette.FirstOrDefault(
                c => _players.All(p => p.Color != c));

            if (color is null)
            {
                return null;   // 所有颜色都被占了
            }

            var player = new Player
            {
                Id = Guid.NewGuid().ToString(),
                Name = name,
                Color = color
            };

            _players.Add(player);
            return player;
        }
    }

    /// <summary>按 Id 删除玩家。返回是否真的删掉了。</summary>
    public bool RemovePlayer(string playerId)
    {
        lock (_sync)
        {
            bool removed = _players.RemoveAll(p => p.Id == playerId) > 0;

            // 最后一名玩家离开 → 清空整个游戏场地，开始新会话
            if (removed && _players.Count == 0)
            {
                _points.Clear();
            }

            return removed;
        }
    }

    /// <summary>给某玩家添加一个点，返回这个点。</summary>
    /// <summary>给某玩家添加一个点，返回这个点。</summary>
    public GamePoint AddPoint(string playerId, float x, float y)
    {
        lock (_sync)
        {
            // 找到玩家，把他的颜色复制到点上（此刻固定）
            Player? player = _players.FirstOrDefault(p => p.Id == playerId);

            var point = new GamePoint
            {
                X = x,
                Y = y,
                PlayerId = playerId,
                Color = player?.Color ?? string.Empty
            };

            _points.Add(point);
            return point;
        }
    }

    /// <summary>返回玩家列表的副本。</summary>
    public List<Player> GetPlayersSnapshot()
    {
        lock (_sync) return _players.ToList();
    }

    /// <summary>返回点列表的副本。</summary>
    public List<GamePoint> GetPointsSnapshot()
    {
        lock (_sync) return _points.ToList();
    }
}