using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Rectangle = PaintApp.Models.Shapes.Rectangle;

namespace PaintApp.Models.Interactions
{
    class Resize : ShapeInteractions
    {
        private Shape _resizedShaped;
        private Action<Shape> _setResizedShape;

        public Resize(List<Shape> shapes) : base(shapes) { }

        public override void onMouseDown(Point location)
        {
            throw new NotImplementedException();
        }
        public override void onMouseMove(Point location)
        {
            throw new NotImplementedException();
        }
        public override void onMouseUp(Point location) 
        { 
            throw new NotImplementedException(); 
        }
    }
}
