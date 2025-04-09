using System;
using System.Drawing;
using PaintApp.Models.Interfaces;

namespace PaintApp.Models.Shapes
{
    abstract class Shape : IShape
    {
        public Point Position { get; set; }
        public Color Color { get; set; }
        public bool Selected { get; set; }

        protected Shape(Point position, Color color)
        {
            Position = position;
            Color = color;
        }  

        public void SetColor(Color color)
        {
            Color = color;
        }
        public abstract void Fill(Graphics g, Brush brush);

        public abstract bool Contains(Point point); 

        public abstract double CalculateArea();
        public abstract void Draw(Graphics g, Pen pen);
    }
}
