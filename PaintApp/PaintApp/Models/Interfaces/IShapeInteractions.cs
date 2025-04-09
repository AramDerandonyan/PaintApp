using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Interfaces
{
    public interface IShapeInteractions
    {
        void onMouseDown(Point location);
        void onMouseMove(Point location);
        void onMouseUp(Point location);
    }
}
