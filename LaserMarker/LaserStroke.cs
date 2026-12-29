using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaserMarker
{
    public class LaserStroke
    {
        private List<Point> points = new List<Point>();
        private DateTime lastActivity = DateTime.Now;
        private int fadeDelayMs;
        private int fadeDurationMs;
        private Color color;
        private int alpha;
        private int size;

        public DateTime LastActivity => lastActivity;
        public int FadeDelayMs => fadeDelayMs;
        public int FadeDurationMs => fadeDurationMs;
        public int Size => size;

        public LaserStroke(Color color, int alpha, int size, int fadeDelayMs, int fadeDurationMs)
        {
            this.color = Color.FromArgb(255, color);
            this.alpha = alpha;
            this.size = size;
            this.fadeDelayMs = fadeDelayMs;
            this.fadeDurationMs = fadeDurationMs;
        }

        public void AddPoint(Point p) => points.Add(p);
        public void ResetFadeTimer() => lastActivity = DateTime.Now;

        public bool IsExpired =>
            (DateTime.Now - lastActivity).TotalMilliseconds > fadeDelayMs + fadeDurationMs;

        public byte GetEffectiveAlpha()
        {
            var elapsed = (DateTime.Now - lastActivity).TotalMilliseconds;
            double fade;
            if (elapsed <= fadeDelayMs)
                fade = 1.0;
            else
                fade = 1.0 - Math.Min((elapsed - fadeDelayMs) / fadeDurationMs, 1.0);
            return (byte)(alpha * fade);
        }

        public void Draw(Graphics g)
        {
            if (points.Count < 2) return;

            using (var pen = new Pen(color, size))
            {
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                g.DrawLines(pen, points.ToArray());
            }
        }

        public void DrawWithOffset(Graphics g, Point offset)
        {
            if (points.Count < 2) return;
            var shifted = new Point[points.Count];
            for (int i = 0; i < points.Count; i++)
                shifted[i] = new Point(points[i].X + offset.X, points[i].Y + offset.Y);

            using (var pen = new Pen(color, size))
            {
                pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                g.DrawLines(pen, shifted);
            }
        }

        public Rectangle GetBounds()
        {
            if (points.Count == 0) return Rectangle.Empty;
            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;
            foreach (var p in points)
            {
                if (p.X < minX) minX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.X > maxX) maxX = p.X;
                if (p.Y > maxY) maxY = p.Y;
            }
            int margin = size + 4;
            return new Rectangle(minX - margin, minY - margin, maxX - minX + margin * 2, maxY - minY + margin * 2);
        }
    }
}
