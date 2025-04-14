using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Actions
{
    public class MoveShape : Actions
    {
        private Point _oldPosition;
        private Point _newPosition;

        public MoveShape(List<Shape> shapes, Shape shape, Point oldPos, Point newPos)
            : base(shapes)
        {
            affectedShape = shape;
            _oldPosition = oldPos;
            _newPosition = newPos;
        }

        public override void Execute()
        {
            affectedShape.Position = _newPosition;
        }

        public override void Undo()
        {
            affectedShape.Position = _oldPosition;
        }
    }
}

