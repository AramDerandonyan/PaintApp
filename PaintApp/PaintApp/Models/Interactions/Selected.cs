using PaintApp.Models.Actions;
using PaintApp.Models.Shapes;
using PaintApp.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Interactions
{
    class Selected : ShapeInteractions
    {
        private Shape _selectedShape;
        private Action<Shape> _setSelectedShape;
        private ActionManager _actionManager;

        public bool HasSelected { get; private set; }


        public Selected(List<Shape> shapes, Action<Shape> setSelectedShape, ActionManager actionManager) : base(shapes)
        {
            _setSelectedShape = setSelectedShape;
            _actionManager = actionManager;
        }

        public override void onMouseDown(Point location)
        {
            _selectedShape = _shapes.FirstOrDefault(shape => shape.Contains(location));

            if (_selectedShape != null)
            {
                _setSelectedShape(_selectedShape);
                _selectedShape.Selected = true;

                foreach (var other in _shapes.Where(s => s != _selectedShape))
                    other.Selected = false;

                int oldWidth = _selectedShape.Width;
                int oldHeight = _selectedShape.Height;
                Color oldColor = _selectedShape.Color;

                var form = new ShapeDetailsScene(_selectedShape);
                if(form.ShowDialog() == DialogResult.OK)
                {
                    int newWidth = form.ShapeWidth;
                    int newHeight = form.ShapeHeight;
                    Color newColor = form.ShapeColor;

                    if (oldWidth != newWidth || oldHeight != newHeight)
                    {
                        var resizeAction = new Actions.Size(_shapes, _selectedShape, oldWidth, newWidth, oldHeight, newHeight);
                        _actionManager.ExecuteAction(resizeAction);
                    }

                    if (oldColor != newColor)
                    {
                        var colorAction = new Actions.ColorChange(_shapes, _selectedShape, oldColor, newColor);
                        _actionManager.ExecuteAction(colorAction);
                    }
                }
                ;

                _selectedShape.Selected = false;
                _setSelectedShape(null);
            }
        }

        public override void onMouseMove(Point location)
        {
            // Not used for selected
        }

        public override void onMouseUp(Point location)
        {
            // Not used for selected
        }
    }
}
