using PaintApp.Models.Interfaces;
using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Actions
{
    public abstract class Actions : IActions
    {
        protected List<Shape> Shapes;
        protected Shape affectedShape;

        protected Actions(List<Shape> shapes)
        {
            Shapes = shapes;
        }

        public abstract void Execute();
        public abstract void Undo();
    }
}
