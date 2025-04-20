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
        public bool HasSelected { get; private set; }


        public Selected(List<Shape> shapes, Action<Shape> setSelectedShape) : base(shapes)
        {
            _setSelectedShape = setSelectedShape;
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

                var form = new ShapeDetailsScene(_selectedShape);
                if(form.ShowDialog() == DialogResult.OK)
                {
                    _selectedShape.Width = form.ShapeWidth;
                    _selectedShape.Height = form.ShapeHeight;
                    _selectedShape.Color = form.ShapeColor;
                };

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
