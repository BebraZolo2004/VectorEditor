using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using VectorEditor.Shapes;

namespace VectorEditor.Services
{
    public class CanvasManager
    {
        public List<Shape> Shapes { get; private set; } = new();

        public void AddShape(Shape shape)
        {
            Shapes.Add(shape);
        }

        public void DrawAll(Graphics g)
        {
            foreach (var shape in Shapes)
            {
                shape.Draw(g);
            }
        }

        public Shape? GetShapeAt(Point p)
        {
            return Shapes.LastOrDefault(s => s.Contains(p));
        }

        public void ClearSelection()
        {
            foreach (var shape in Shapes)
            {
                shape.IsSelected = false;
            }
        }
    }
}