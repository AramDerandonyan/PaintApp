    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Interfaces
{
    public interface IActions
    {
        void Execute();
        void Undo();
    }
}
