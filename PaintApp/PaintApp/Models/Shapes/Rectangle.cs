using System;
using System.Drawing;

namespace PaintApp.Models.Shapes
{
    class Rectangle : Shape
    {
        private int Width { get; set; }
        private int Height { get; set; }

        public Rectangle(Point position, int width, int height, Color color)
            : base(position, color)
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override bool Contains(Point point)
        {
            return point.X >= Position.X && point.X <= Position.X + Width &&
                   point.Y >= Position.Y && point.Y <= Position.Y + Height;
        }
        public override void Fill(Graphics g, Brush brush)
        {
            g.FillRectangle(brush, new RectangleF(Position.X, Position.Y, Width, Height));
        }

        public override void Draw(Graphics g, Pen pen)
        {
            //using (Pen pen = new Pen(Color, 3))
            //{
                g.DrawRectangle(pen, Position.X, Position.Y, Width, Height);
           // }
        }
    }
}
