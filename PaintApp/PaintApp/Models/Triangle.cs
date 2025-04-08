using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models
{
    class Triangle : Shape
    {
        private Point PointA { get; set; }
        private Point PointB { get; set; }
        private Point PointC { get; set; }

        public Triangle(Point pointA, Point pointB, Point pointC, Color color)
            : base(pointA, color)
        {
            PointA = pointA;
            PointB = pointB;
            PointC = pointC;
        }

        public override double CalculateArea()
        {
            return
                Math.Abs((PointA.X * (PointB.Y - PointC.Y) +
                             PointB.X * (PointC.Y - PointA.Y) +
                             PointC.X * (PointA.Y - PointB.Y)) / 2.0);
        }

        public override bool Contains(Point point)
        {
            double areaABC = Math.Abs(PointA.X * (PointB.Y - PointC.Y) + PointB.X * (PointC.Y - PointA.Y) + PointC.X * (PointA.Y - PointB.Y)) / 2.0;

            double areaPAB = Math.Abs(point.X * (PointA.Y - PointB.Y) + PointA.X * (PointB.Y - point.Y) + PointB.X * (point.Y - PointA.Y)) / 2.0;
            double areaPBC = Math.Abs(point.X * (PointB.Y - PointC.Y) + PointB.X * (PointC.Y - point.Y) + PointC.X * (point.Y - PointB.Y)) / 2.0;
            double areaPCA = Math.Abs(point.X * (PointC.Y - PointA.Y) + PointC.X * (PointA.Y - point.Y) + PointA.X * (point.Y - PointC.Y)) / 2.0;

            return areaABC == (areaPAB + areaPBC + areaPCA);
        }

        public override void Fill(Graphics g, Brush brush)
        {
            Point[] points = new Point[] { PointA, PointB, PointC };
            g.FillPolygon(brush, points);
        }

        public override void Draw(Graphics g, Pen pen)
        {
           // using (Pen pen = new Pen(Color, 3))
            //{
                Point[] points = { PointA, PointB, PointC };
                g.DrawPolygon(pen, points);
           // }
        }
    }
}
