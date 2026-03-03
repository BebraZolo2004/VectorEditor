using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.Json;
using VectorEditor.Shapes;
using VectorEditor.Services;

namespace VectorEditor
{
    public partial class MainForm : Form
    {
        private CanvasManager manager = new CanvasManager();

        private string currentTool = "Rectangle";
        private Color currentColor = ColorTranslator.FromHtml("#f1eaca");

        private bool isDrawing = false;
        private bool isMoving = false;

        private Point startPoint;
        private Point lastMousePosition;

        private Shape? currentShape;
        private Shape? selectedShape;

        public MainForm()
        {
            InitializeComponent();

            canvasPanel.GetType()
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance |
                    System.Reflection.BindingFlags.NonPublic)!
                .SetValue(canvasPanel, true, null);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            int totalWidth = toolbarPanel.Controls.Cast<Control>()
                .Sum(c => c.Width + c.Margin.Horizontal);

            toolbarPanel.Padding = new Padding(
                (toolbarPanel.Width - totalWidth) / 2,
                5,
                0,
                5);
        }

        private void canvasPanel_Paint(object sender, PaintEventArgs e)
        {
            manager.DrawAll(e.Graphics);
        }

        private void canvasPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            startPoint = e.Location;

            isDrawing = false;
            isMoving = false;

            var shape = manager.GetShapeAt(e.Location);

            if (shape != null)
            {
                manager.ClearSelection();

                shape.IsSelected = true;
                selectedShape = shape;

                isMoving = true;
                lastMousePosition = e.Location;

                canvasPanel.Invalidate();
                return;
            }

            isDrawing = true;

            manager.ClearSelection();
            selectedShape = null;

            switch (currentTool)
            {
                case "Rectangle":
                    currentShape = new RectangleShape();
                    break;

                case "Ellipse":
                    currentShape = new EllipseShape();
                    break;

                case "Line":
                    currentShape = new LineShape();
                    break;
            }

            if (currentShape != null)
            {
                currentShape.Position = startPoint;
                currentShape.FillColor = currentColor;

                manager.AddShape(currentShape);
            }
        }

        private void canvasPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMoving && selectedShape != null)
            {
                int dx = e.X - lastMousePosition.X;
                int dy = e.Y - lastMousePosition.Y;

                selectedShape.Move(dx, dy);

                lastMousePosition = e.Location;

                canvasPanel.Invalidate();
                return;
            }

            if (!isDrawing || currentShape == null)
                return;

            if (currentShape is LineShape line)
            {
                line.EndPoint = e.Location;
            }
            else
            {
                int x = Math.Min(startPoint.X, e.X);
                int y = Math.Min(startPoint.Y, e.Y);

                int width = Math.Abs(e.X - startPoint.X);
                int height = Math.Abs(e.Y - startPoint.Y);

                currentShape.Position = new Point(x, y);
                currentShape.Width = width;
                currentShape.Height = height;
            }

            canvasPanel.Invalidate();
        }

        private void canvasPanel_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
            isMoving = false;

            currentShape = null;
        }

        private void btnRectangle_Click(object sender, EventArgs e)
        {
            currentTool = "Rectangle";
        }

        private void btnEllipse_Click(object sender, EventArgs e)
        {
            currentTool = "Ellipse";
        }

        private void btnLine_Click(object sender, EventArgs e)
        {
            currentTool = "Line";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            isDrawing = false;
            isMoving = false;

            if (selectedShape != null)
            {
                manager.Shapes.Remove(selectedShape);

                selectedShape = null;
                canvasPanel.Invalidate();
            }
        }

        private void btnFront_Click(object sender, EventArgs e)
        {
            if (selectedShape == null) return;

            var list = manager.Shapes;

            int index = list.IndexOf(selectedShape);

            if (index < list.Count - 1)
            {
                list.RemoveAt(index);
                list.Insert(index + 1, selectedShape);

                canvasPanel.Invalidate();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (selectedShape == null) return;

            var list = manager.Shapes;

            int index = list.IndexOf(selectedShape);

            if (index > 0)
            {
                list.RemoveAt(index);
                list.Insert(index - 1, selectedShape);

                canvasPanel.Invalidate();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "JSON files (*.json)|*.json";
            dialog.Title = "Save Drawing";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    IncludeFields = true
                };

                string json = JsonSerializer.Serialize(manager.Shapes, options);

                File.WriteAllText(dialog.FileName, json);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "JSON files (*.json)|*.json";
            dialog.Title = "Load Drawing";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string json = File.ReadAllText(dialog.FileName);

                var options = new JsonSerializerOptions
                {
                    IncludeFields = true
                };

                var shapes = JsonSerializer.Deserialize<List<Shape>>(json, options);

                if (shapes != null)
                {
                    manager.Shapes.Clear();
                    manager.Shapes.AddRange(shapes);

                    canvasPanel.Invalidate();
                }
            }
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            using ColorDialog dialog = new ColorDialog();

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                currentColor = dialog.Color;
            }
        }
    }
}