using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Actions
{
    internal class ColorChange : Actions
    {
        private Color _oldColor;
        private Color _newColor;
        public ColorChange(List<Shape> shapes, Shape shape, Color oldColor, Color newColor)
            : base(shapes)
        {
            affectedShape = shape;
            _oldColor = oldColor;
            _newColor = newColor;
        }
        public override void Execute()
        {
            affectedShape.Color = _newColor;
        }
        public override void Undo()
        {
            affectedShape.Color = _oldColor;
        }
    }
    
    }

