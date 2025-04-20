using PaintApp.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaintApp.Models.Actions
{
    public class ActionManager
    {
        private Stack<Actions> _undoStack = new Stack<Actions>();
        private Stack<Actions> _redoStack = new Stack<Actions>();

        public void ExecuteAction(Actions action)
        {
            action.Execute();
            _undoStack.Push(action);
            _redoStack.Clear();
        }
        public void Undo()
        {
            if (_undoStack.Count == 0) return;

            var action = _undoStack.Pop();
            action.Undo();
            _redoStack.Push(action);
        }
        public void Redo()
        {
            if (_redoStack.Count == 0) return;

            var action = _redoStack.Pop();
            action.Execute();
            _undoStack.Push(action);
        }
    }
}
