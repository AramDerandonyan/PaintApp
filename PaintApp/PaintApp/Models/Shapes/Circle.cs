using Newtonsoft.Json;
using System;
using System.Drawing;

namespace PaintApp.Models.Shapes
{
    [JsonObject(IsReference = false)]
    public class Circle : Shape
    {
        [JsonProperty]
        public int WidthValue { get; }
        [JsonProperty]
        public int HeightValue { get; }
        [JsonConstructor]
        public Circle(Point position, int widthValue, int heightValue, int argbColor)
            : base(position, Color.FromArgb(argbColor))
        {
            WidthValue = widthValue;
            HeightValue = heightValue;
        }

        public Circle(Point position, int width, int height, Color color)
            : base(position, color)
        {
            WidthValue = width;
            HeightValue = height;
        }

        public override int Width => WidthValue;
        public override int Height => HeightValue;

        public override double CalculateArea()
        {
            return Math.PI * (Width / 2.0) * (Height / 2.0);
        }

        public override bool Contains(Point point)
        {
            double dx = point.X - Position.X;
            double dy = point.Y - Position.Y;

            double rx = Width / 2.0;
            double ry = Height / 2.0;

            return dx * dx / (rx * rx) + dy * dy / (ry * ry) <= 1.0;
        }
        public override void Fill(Graphics g, Brush brush)
        {
            g.FillEllipse(brush, new RectangleF(Position.X, Position.Y, Width, Height));
        }

        public override void Draw(Graphics g, Pen pen)
        {
            //using (Pen pen = new Pen(Color, 3))
           // {
                g.DrawEllipse(pen, Position.X - Width / 2, Position.Y - Height / 2, Width, Height);
            //}
        }
    }
}
