using PaintApp.Models.Interfaces;
using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Interactions
{
    abstract class ShapeInteractions : IShapeInteractions
    {
        protected List<Shape> _shapes;

        protected ShapeInteractions(List<Shape> shapes)
        {
            _shapes = shapes;
        }

        public abstract void onMouseDown(Point location);

        public abstract void onMouseMove(Point location);
        public abstract void onMouseUp(Point location);
    }
}
