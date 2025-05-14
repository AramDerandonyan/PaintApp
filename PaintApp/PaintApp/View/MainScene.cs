using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using Rectangle = PaintApp.Models.Shapes.Rectangle;
using Circle = PaintApp.Models.Shapes.Circle;
using Triangle = PaintApp.Models.Shapes.Triangle;

using PaintApp.Scenes;
using PaintApp.View;
using PaintApp.Models.Shapes;
using PaintApp.Models.Interfaces;
using PaintApp.Models.Interactions;
using System.Drawing.Drawing2D;
using PaintApp.Models.Actions;
using PaintApp.Serialization;
using Newtonsoft.Json;
using System.Security.Cryptography;


namespace PaintApp
{
    public partial class MainScene : Form
    {
        private bool isRectangle = false;
        private bool isCircle = false;
        private bool isTriangle = false;

        private int _rectangleWidth;
        private int _rectangleHeight;
        private Color _rectangleColor;

        private int _circleWidth;
        private int _circleHeight;
        private Color _circleColor;

        private int _triangleWidth;
        private int _triangleHeight;
        private Color _triangleColor;

        private Shape _hoveredShape = null;
        private Shape _selectedShape = null;

        private Hover _hoverInteraction;
        private Drag _dragInteraction;
        private Selected _selectedInteraction;

        private List<Shape> _shapes = new List<Shape>();
        private ActionManager _actionManager = new ActionManager();

        public MainScene()
        {
            InitializeComponent();
            DoubleBuffered = true;

            _hoverInteraction = new Hover(_shapes, SetHoveredShape);
            _selectedInteraction = new Selected(_shapes, SetSelectedShape, _actionManager);
            _dragInteraction = new Drag(_shapes, _actionManager);
        }

        private void SetSelectedShape(Shape shape)
        {
            if (_selectedShape != shape)
            {
                _selectedShape = shape;
                Invalidate();
            }
        }

        private void SetHoveredShape(Shape shape)
        {
            if (_hoveredShape != shape)
            {
                _hoveredShape = shape;
                Invalidate();
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void rectangleBtn_Click(object sender, EventArgs e)
        {
            isCircle = false;
            isTriangle = false;
            isRectangle = true;

            RectangleParams rectangleParams = new RectangleParams();
            if (rectangleParams.ShowDialog() == DialogResult.OK)
            {
                _rectangleWidth = rectangleParams.width;
                _rectangleHeight = rectangleParams.height;
                _rectangleColor = rectangleParams.color;
            }
        }

        private void circleBtn_Click(object sender, EventArgs e)
        {
            isRectangle = false;
            isTriangle = false;
            isCircle = true;

            CircleParams circleParams = new CircleParams();
            if (circleParams.ShowDialog() == DialogResult.OK)
            {
                _circleWidth = circleParams.width;
                _circleHeight = circleParams.height;
                _circleColor = circleParams.color;
            }
        }

        private void triangleBtn_Click(object sender, EventArgs e)
        {
            isRectangle = false;
            isCircle = false;
            isTriangle = true;

            TriangleParams triangleParams = new TriangleParams();
            if (triangleParams.ShowDialog() == DialogResult.OK)
            {
                _triangleWidth = triangleParams.width;
                _triangleHeight = triangleParams.height;
                _triangleColor = triangleParams.color;
            }
        }

        private void MainScene_MouseClick(object sender, MouseEventArgs e)
        {
            if (isRectangle)
            {
                Shape rect = new Rectangle(new Point(e.X, e.Y), _rectangleWidth, _rectangleHeight, _rectangleColor);
                //_shapes.Add(rect);
                var action = new AddShape(_shapes, rect);
                _actionManager.ExecuteAction(action);
            }
            else if (isCircle)
            {
                Shape circle = new Circle(new Point(e.X, e.Y), _circleWidth, _circleHeight, _circleColor);
                //_shapes.Add(circle);
                var action = new AddShape(_shapes, circle);
                _actionManager.ExecuteAction(action);
            }
            else if (isTriangle)
            {
                Point p1 = new Point(e.X, e.Y);
                Point p2 = new Point(e.X - _triangleWidth / 2, e.Y + _triangleHeight);
                Point p3 = new Point(e.X + _triangleWidth / 2, e.Y + _triangleHeight);
                Shape triangle = new Triangle(p1, p2, p3, _triangleColor);
                //_shapes.Add(triangle);
                var action = new AddShape(_shapes, triangle);
                _actionManager.ExecuteAction(action);
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (var shape in _shapes)
            {
                if (shape == _selectedShape)
                {
                    using (var fillBrush = new SolidBrush(Color.FromArgb(100, shape.Color)))
                    using (var outlinePen = new Pen(shape.Color, 3) { DashStyle = DashStyle.Solid })
                    {
                        shape.Fill(e.Graphics, fillBrush);
                        shape.Draw(e.Graphics, outlinePen);
                    }
                }
                else if (shape == _hoveredShape)
                {
                    using (var hoverPen = new Pen(shape.Color, 3) { DashStyle = DashStyle.Dash })
                    {
                        shape.Draw(e.Graphics, hoverPen);
                    }
                }
                else
                {
                    using (var normalPen = new Pen(shape.Color, 2))
                    {
                        shape.Draw(e.Graphics, normalPen);
                    }
                }
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            var clearAction = new ClearAllShapes(_shapes);
            _actionManager.ExecuteAction(clearAction);
            Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            isRectangle = false;
            isCircle = false;
            isTriangle = false;
        }

        private void MainScene_MouseDown_1(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
                _dragInteraction.onMouseDown(e.Location);
            if (e.Button == MouseButtons.Left)
                _selectedInteraction.onMouseDown(e.Location);

            this.Invalidate();
        }

        private void MainScene_MouseMove(object sender, MouseEventArgs e)
        {
            _hoverInteraction.onMouseMove(e.Location);
            _dragInteraction.onMouseMove(e.Location);
            this.Invalidate();
        }

        private void MainScene_MouseUp(object sender, MouseEventArgs e)
        {
            _dragInteraction.onMouseUp(e.Location);
            this.Invalidate();
        }

        private void undoBtn_Click(object sender, EventArgs e)
        {
            _actionManager.Undo();
            Invalidate();
        }

        private void redoBtn_Click(object sender, EventArgs e)
        {
            _actionManager.Redo();
            Invalidate();
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "JSON Files (*.json)|*.json";
                saveDialog.Title = "Save Shapes";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = ShapeSerializer.SerializeShapes(_shapes);
                        File.WriteAllText(saveDialog.FileName, json);
                        MessageBox.Show("Shapes saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error saving shapes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void loadBtn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Filter = "JSON Files (*.json)|*.json";
                openDialog.Title = "Load Shapes";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = File.ReadAllText(openDialog.FileName);
                        var loadedShapes = ShapeSerializer.DeserializeShapes(json);
                        _shapes.Clear();
                        _shapes.AddRange(loadedShapes);

                        _hoverInteraction = new Hover(_shapes, SetHoveredShape);
                        _dragInteraction = new Drag(_shapes, _actionManager);
                        _selectedInteraction = new Selected(_shapes, SetSelectedShape, _actionManager);

                        Invalidate();
                        MessageBox.Show("Shapes loaded successfully.", "Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error loading shapes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void shapeSummaryBtn_Click(object sender, EventArgs e)
        {
            var summaryForm = new ShapeSummaryScene(_shapes);
            summaryForm.Show();
        
        }
    }
}
