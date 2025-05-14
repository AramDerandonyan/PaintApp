using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Shapes
{
    [JsonObject(IsReference = false)]
    public class Triangle : Shape
    {
        [JsonProperty]
        private Point OffsetB { get; set; }
        [JsonProperty]
        private Point OffsetC { get; set; }

        [JsonProperty("Width")]
        public int WidthValue { get; set; }

        [JsonProperty("Height")]
        public int HeightValue { get; set; }

        public Triangle(Point pointA, Point pointB, Point pointC, Color color)
            : base(pointA, color)
        {
            OffsetB = new Point(pointB.X - pointA.X, pointB.Y - pointA.Y);
            OffsetC = new Point(pointC.X - pointA.X, pointC.Y - pointA.Y);

            int[] xCoords = { pointA.X, pointB.X, pointC.X };
            int[] yCoords = { pointA.Y, pointB.Y, pointC.Y };
            WidthValue = xCoords.Max() - xCoords.Min();
            HeightValue = yCoords.Max() - yCoords.Min();
        }

        [JsonConstructor]
        public Triangle(
            Point position,
            int argbColor,
            Point offsetB,
            Point offsetC,
            [JsonProperty("Width")] int widthValue,
            [JsonProperty("Height")] int heightValue)
            : base(position, Color.FromArgb(argbColor))
        {
            OffsetB = offsetB;
            OffsetC = offsetC;
            WidthValue = widthValue;
            HeightValue = heightValue;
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

        private Point PointA => Position;
        private Point PointB => new Point(Position.X + OffsetB.X, Position.Y + OffsetB.Y);
        private Point PointC => new Point(Position.X + OffsetC.X, Position.Y + OffsetC.Y);

        public override double CalculateArea()
        {
            return
                Math.Abs((PointA.X * (PointB.Y - PointC.Y) +
                          PointB.X * (PointC.Y - PointA.Y) +
                          PointC.X * (PointA.Y - PointB.Y)) / 2.0);
        }

        public override bool Contains(Point point)
        {
            double areaABC = CalculateArea();

            double areaPAB = Math.Abs(point.X * (PointA.Y - PointB.Y) + PointA.X * (PointB.Y - point.Y) + PointB.X * (point.Y - PointA.Y)) / 2.0;
            double areaPBC = Math.Abs(point.X * (PointB.Y - PointC.Y) + PointB.X * (PointC.Y - point.Y) + PointC.X * (point.Y - PointB.Y)) / 2.0;
            double areaPCA = Math.Abs(point.X * (PointC.Y - PointA.Y) + PointC.X * (PointA.Y - point.Y) + PointA.X * (point.Y - PointC.Y)) / 2.0;

            return Math.Abs(areaABC - (areaPAB + areaPBC + areaPCA)) < 1e-9;
        }

        public override void Fill(Graphics g, Brush brush)
        {
            Point[] points = new Point[] { PointA, PointB, PointC };
            g.FillPolygon(brush, points);
        }

        public override void Draw(Graphics g, Pen pen)
        {
            Point[] points = { PointA, PointB, PointC };
            g.DrawPolygon(pen, points);
        }
    }
}
