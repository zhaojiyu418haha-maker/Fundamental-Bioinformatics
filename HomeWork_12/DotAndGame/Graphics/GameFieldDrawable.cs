using Microsoft.Maui.Graphics;
using DotAndGame.Shared;

namespace DotAndGame.Graphics;

public class GameFieldDrawable : IDrawable
{
    public List<GamePoint> Points { get; } = new();

    public void Draw(
    ICanvas canvas,
    RectF dirtyRect)
    {
        // 1. 画白色背景
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(dirtyRect);

        // 2. 每个点用自己的颜色画
        foreach (GamePoint point in Points)
        {
            float x = point.X * dirtyRect.Width;
            float y = point.Y * dirtyRect.Height;

            // 颜色字符串为空时回退黑色（防御性处理）
            canvas.FillColor = string.IsNullOrWhiteSpace(point.Color)
                ? Colors.Black
                : Color.FromArgb(point.Color);

            canvas.FillCircle(x, y, 5);
        }
    }
}