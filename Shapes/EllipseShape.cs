using System.Drawing;

namespace VectorEditor.Shapes
{
    public class EllipseShape : Shape
    {
        public override void Draw(Graphics g)
        {
            using var brush = new SolidBrush(FillColor);
            g.FillEllipse(brush, Position.X, Position.Y, Width, Height);

            if (IsSelected)
            {
                using var pen = new Pen(Color.Black)
                { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

                g.DrawEllipse(pen, Position.X, Position.Y, Width, Height);
            }
        }

        public override bool Contains(Point p)
        {
            return new Rectangle(Position.X, Position.Y, Width, Height).Contains(p);
        }
    }
}