using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Actions
{
    internal class Size : Actions
    {
        private int _oldWidth;
        private int _newWidth;
        private int _oldHeight;
        private int _newHeight;
        public Size(List<Shape> shapes, Shape shape, int oldWidth, int newWidth, int oldHeight, int newHeight)
            : base(shapes)
        {
            affectedShape = shape;
            _oldWidth = oldWidth;
            _oldHeight = oldHeight;
            _newWidth = newWidth;
            _newHeight = newHeight;
        }
        public override void Execute()
        {
            affectedShape.Width = _newWidth;
            affectedShape.Height = _newHeight;
        }
        public override void Undo()
        {
            affectedShape.Width = _oldWidth;
            affectedShape.Height = _oldHeight;
        }
    }
}
