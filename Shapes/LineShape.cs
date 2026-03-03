using System.Drawing;

namespace VectorEditor.Shapes
{
    public class LineShape : Shape
    {
        public Point EndPoint { get; set; }

        public override void Draw(Graphics g)
        {
            using var pen = new Pen(FillColor, 2);
            g.DrawLine(pen, Position, EndPoint);
        }

        public override bool Contains(Point p)
        {
            var rect = new Rectangle(
                Math.Min(Position.X, EndPoint.X),
                Math.Min(Position.Y, EndPoint.Y),
                Math.Abs(Position.X - EndPoint.X),
                Math.Abs(Position.Y - EndPoint.Y));

            return rect.Contains(p);
        }

        public override void Move(int dx, int dy)
        {
            base.Move(dx, dy);
            EndPoint = new Point(EndPoint.X + dx, EndPoint.Y + dy);
        }
    }
}