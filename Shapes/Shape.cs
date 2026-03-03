using System.Drawing;
using System.Text.Json.Serialization;

namespace VectorEditor.Shapes
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(RectangleShape), "rectangle")]
    [JsonDerivedType(typeof(EllipseShape), "ellipse")]
    [JsonDerivedType(typeof(LineShape), "line")] 
    public abstract class Shape
    {
        public Point Position { get; set; }

        public int Width { get; set; }
        public int Height { get; set; }

        [JsonIgnore]
        public Color FillColor { get; set; }

        public string FillColorJson
        {
            get => ColorTranslator.ToHtml(FillColor);
            set => FillColor = ColorTranslator.FromHtml(value);
        }

        public bool IsSelected { get; set; }

        public abstract void Draw(Graphics g);
        public abstract bool Contains(Point p); 

        public virtual void Move(int dx, int dy)
        {
            Position = new Point(Position.X + dx, Position.Y + dy);
        }
    }
}