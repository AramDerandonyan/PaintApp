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


namespace PaintApp
{
    public partial class MainScene : Form
    {
        private bool isRectangle = false;
        private bool isCircle = false;
        private bool isTriangle = false;

        private int _rectangleWidth;
        private int _rectangleHeight;

        private int _circleWidth;
        private int _circleHeight;

        private int _triangleWidth;
        private int _triangleHeight;

        private bool _isDragging = false;
        private Point _dragOffset;
        private Point _mouseDownLocation;
        private bool _mouseDownOnShape = false;


        private Shape _hoveredShape = null;
        private Shape _selectedShape = null;

        private ShapeInteractions _currentInteraction;
        private List<Shape> _shapes = new List<Shape>();

        public MainScene()
        {
            InitializeComponent();

            _currentInteraction = new Drag(_shapes);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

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
            }
        }

        private void MainScene_MouseClick(object sender, MouseEventArgs e)
        {
            if (isRectangle)
            {
                Shape rect = new Rectangle(new Point(e.X, e.Y), _rectangleWidth, _rectangleHeight, Color.Red); //Width = 100, Height = 50

                _shapes.Add(rect);
                this.Invalidate();
            }
            else if (isCircle)
            {
                Shape circle = new Circle(new Point(e.X, e.Y), _circleWidth, _circleHeight, Color.Blue);
                _shapes.Add(circle);
                this.Invalidate();
            }
            else if (isTriangle)
            {
                Point p1 = new Point(e.X, e.Y);
                Point p2 = new Point(e.X - _triangleWidth / 2, e.Y + _triangleHeight);
                Point p3 = new Point(e.X + _triangleWidth / 2, e.Y + _triangleHeight);
                Shape triangle = new Triangle(p1, p2, p3, Color.Green);

                _shapes.Add(triangle);
                this.Invalidate();
            }

        }

        /*protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (Shape shape in _shapes)
            {
                shape.Draw(e.Graphics);
            }
        }*/

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (var shape in _shapes)
            {
                if (shape == _selectedShape)
                {
                    using (Brush fillBrush = new SolidBrush(shape.Color))
                    {
                        shape.Fill(e.Graphics, fillBrush);
                    }

                    using (Pen outlinePen = new Pen(Color.Black, 3))
                    {
                        shape.Draw(e.Graphics, outlinePen);
                    }
                }
                else if (shape == _hoveredShape)
                {
                    using (Pen dashedPen = new Pen(shape.Color, 3))
                    {
                        dashedPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                        shape.Draw(e.Graphics, dashedPen);
                    }
                }
                else
                {
                    using (Pen normalPen = new Pen(shape.Color, 3))
                    {
                        shape.Draw(e.Graphics, normalPen);
                    }
                }
            }
        }





        private void clearBtn_Click(object sender, EventArgs e)
        {

            _shapes.Clear();

            this.Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            isRectangle = false;
            isCircle = false;
            isTriangle = false;
        }

        /*private void MainScene_MouseDown_1(object sender, MouseEventArgs e)
        {
            _mouseDownLocation = e.Location;
            _mouseDownOnShape = false;

            foreach (var shape in _shapes)
            {
                if (shape.Contains(e.Location))
                {
                    _selectedShape = shape;

                    _isDragging = false;
                    _mouseDownOnShape = true;
                    _dragOffset = new Point(e.X - shape.Position.X, e.Y - shape.Position.Y);

                    this.Invalidate();
                    break;
                }
            }
        }*/
        private void MainScene_MouseDown_1(object sender, MouseEventArgs e)
        {
            _currentInteraction.onMouseDown(e.Location);
            this.Invalidate();
        }



        /*private void MainScene_MouseMove(object sender, MouseEventArgs e)
        {
            if (_mouseDownOnShape)
            {
                int dx = Math.Abs(e.X - _mouseDownLocation.X);
                int dy = Math.Abs(e.Y - _mouseDownLocation.Y);

                if ((dx > 3 || dy > 3) && _selectedShape != null)
                {
                    _isDragging = true;
                    _selectedShape.Position = new Point(e.X - _dragOffset.X, e.Y - _dragOffset.Y);
                    this.Invalidate();
                    return;
                }
            }

            Shape hovered = null;
            foreach (var shape in _shapes)
            {
                if (shape.Contains(e.Location))
                {
                    hovered = shape;
                    break;
                }
            }

            if (_hoveredShape != hovered)
            {
                _hoveredShape = hovered;
                this.Invalidate();
            }
        }*/
        private void MainScene_MouseMove(object sender, MouseEventArgs e)
        {
            _currentInteraction.onMouseMove(e.Location);
            this.Invalidate();
        }




        /*private void MainScene_MouseUp(object sender, MouseEventArgs e)
        {
            if (_mouseDownOnShape && !_isDragging && _selectedShape != null)
            {
                var shapeDetailsScene = new ShapeDetailsScene();
                shapeDetailsScene.FormClosed += (s, args) =>
                {
                    _selectedShape = null;
                    this.Invalidate();
                };
                shapeDetailsScene.Show();
            }

            _isDragging = false;
            _mouseDownOnShape = false;
        }*/
        private void MainScene_MouseUp(object sender, MouseEventArgs e)
        {
            _currentInteraction.onMouseUp(e.Location);
            this.Invalidate();
        }



    }
}
