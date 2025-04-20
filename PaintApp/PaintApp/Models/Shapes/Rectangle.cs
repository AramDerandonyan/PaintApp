using Newtonsoft.Json;
using System.Drawing;

namespace PaintApp.Models.Shapes
{
    [JsonObject(IsReference = false)]
    public class Rectangle : Shape
    {
        [JsonProperty("Width")]
        public int WidthValue { get; set; }

        [JsonProperty("Height")]
        public int HeightValue { get; set; }

        [JsonConstructor]
        public Rectangle(
            Point position,
            [JsonProperty("Width")] int widthValue,
            [JsonProperty("Height")] int heightValue,
            int argbColor
        ) : base(position, Color.FromArgb(argbColor))
        {
            WidthValue = widthValue;
            HeightValue = heightValue;
        }

        public Rectangle(Point position, int width, int height, Color color)
            : base(position, color)
        {
            WidthValue = width;
            HeightValue = height;
        }

        [JsonIgnore]
        public override int Width
        {
            get => WidthValue;
            set => WidthValue = value;
        }

        [JsonIgnore]
        public override int Height
        {
            get => HeightValue;
            set => HeightValue = value;
        }

        public override double CalculateArea() => Width * Height;

        public override bool Contains(Point point)
        {
            return point.X >= Position.X && point.X <= Position.X + Width &&
                   point.Y >= Position.Y && point.Y <= Position.Y + Height;
        }

        public override void Fill(Graphics g, Brush brush)
        {
            g.FillRectangle(brush, Position.X, Position.Y, Width, Height);
        }

        public override void Draw(Graphics g, Pen pen)
        {
            g.DrawRectangle(pen, Position.X, Position.Y, Width, Height);
        }
    }
}