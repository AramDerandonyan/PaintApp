using System.Drawing;

namespace PaintApp.Models.Interfaces
{
    internal interface IShape
    {
        void Draw(Graphics g, Pen pen);
        double CalculateArea();
        abstract bool Contains(Point point);
        void SetColor(Color color);
        void Fill(Graphics g, Brush brush);
    }
}
