using PaintApp.Models.Interfaces;
using PaintApp.Models.Shapes;
using PaintApp.Models.Actions;
using System.Collections.Generic;
using System.Drawing;

namespace PaintApp.Models.Interactions
{
    class Drag : ShapeInteractions
    {
        private Shape _draggedShape;
        private Point _dragOffset;
        private bool _isDragging;
        private Point _originalPosition;

        private ActionManager _actionManager;

        public Drag(List<Shape> shapes, ActionManager actionManager) : base(shapes)
        {
            _actionManager = actionManager;
        }

        public override void onMouseDown(Point location)
        {
            foreach (var shape in _shapes)
            {
                if (shape.Contains(location))
                {
                    _draggedShape = shape;
                    _originalPosition = shape.Position;
                    _dragOffset = new Point(location.X - shape.Position.X, location.Y - shape.Position.Y);
                    _isDragging = false;
                    break;
                }
            }
        }

        public override void onMouseMove(Point location)
        {
            if (_draggedShape != null)
            {
                int dx = location.X - _draggedShape.Position.X;
                int dy = location.Y - _draggedShape.Position.Y;

                if ((Math.Abs(dx) > 3 || Math.Abs(dy) > 3) && !_isDragging)
                {
                    _isDragging = true;
                }

                if (_isDragging)
                {
                    _draggedShape.Position = new Point(location.X - _dragOffset.X, location.Y - _dragOffset.Y);
                }
            }
        }

        public override void onMouseUp(Point location)
        {
            if (_isDragging && _draggedShape != null)
            {
                Point newPosition = _draggedShape.Position;

                // Only record if position actually changed
                if (_originalPosition != newPosition)
                {
                    var moveAction = new MoveShape(_shapes, _draggedShape, _originalPosition, newPosition);
                    _actionManager.ExecuteAction(moveAction);
                }
            }

            _draggedShape = null;
            _isDragging = false;
        }
    }
}
