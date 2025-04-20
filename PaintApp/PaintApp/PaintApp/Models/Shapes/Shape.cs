using System;
using System.Drawing;
using Newtonsoft.Json;
using PaintApp.Models.Interfaces;

using static System.Windows.Forms.AxHost;

namespace PaintApp.Models.Shapes
{
    public abstract class Shape : IShape
    {
        [JsonProperty]
        public Point Position { get; set; }
        [JsonIgnore]
        public Color Color { get; set; }
        [JsonProperty("Color")]
        public int ArgbColor
        {
            get => Color.ToArgb();
            set => Color = Color.FromArgb(value);
        }
        [JsonIgnore]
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
        [JsonIgnore]
        public virtual int Width { get; set; }
        [JsonIgnore]
        public virtual int Height { get; set; }


        public abstract void Fill(Graphics g, Brush brush);

        public abstract bool Contains(Point point);

        public abstract double CalculateArea();
        public abstract void Draw(Graphics g, Pen pen);
    }
}
