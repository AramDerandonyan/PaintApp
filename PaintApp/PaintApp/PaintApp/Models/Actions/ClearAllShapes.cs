using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Actions
{
    public class ClearAllShapes : Actions
    {
        private List<Shape> _backup;

        public ClearAllShapes(List<Shape> shapes) : base(shapes)
        {
            _backup = new List<Shape>(shapes);
        }

        public override void Execute()
        {
            Shapes.Clear();
        }

        public override void Undo()
        {
            Shapes.AddRange(_backup);
        }
    }
}
