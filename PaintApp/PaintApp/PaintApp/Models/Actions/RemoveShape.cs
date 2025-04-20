using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Actions
{
    class RemoveShape : Actions
    {
        public RemoveShape(List<Shape> _shape, Shape shape) : base(_shape)
        {
            affectedShape = shape;
        }
        public override void Execute()
        {
            Shapes.Remove(affectedShape);
        }
        public override void Undo()
        {
            Shapes.Add(affectedShape);
        }
    }
}
