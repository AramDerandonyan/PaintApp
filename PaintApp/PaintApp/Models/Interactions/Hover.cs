using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Interactions
{
    class Hover : ShapeInteractions
    {
        private Shape _shapeHovered = null;
        private Action<Shape> _setHoveredShape;

        public Hover(List<Shape> shapes, Action<Shape> setHoveredShape) : base(shapes)
        {
            _setHoveredShape = setHoveredShape;
        }

        public override void onMouseDown(Point location)
        {
            // Not used for hover
        }

        public override void onMouseMove(Point location)
        {
            Shape hovered = null;
            foreach (var shape in _shapes)
            {
                if (shape.Contains(location))
                {
                    hovered = shape;
                    break;
                }
            }

            if (_shapeHovered != hovered)
            {
                _shapeHovered = hovered;
                _setHoveredShape?.Invoke(_shapeHovered);
            }
        }

        public override void onMouseUp(Point location)
        {
            // Not used for hover
        }
    }
}
