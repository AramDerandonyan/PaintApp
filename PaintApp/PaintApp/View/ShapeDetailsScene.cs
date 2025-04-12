using PaintApp.Models.Shapes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Rectangle = PaintApp.Models.Shapes.Rectangle;

namespace PaintApp.View
{
    public partial class ShapeDetailsScene : Form
    {
        private Shape _shape;
        public ShapeDetailsScene(Shape shape)
        {
            InitializeComponent();
            _shape = shape;
            LoadShapeDetails();
        }

        private void LoadShapeDetails()
        {
            Shape shapeType = _shape;

            if (_shape is Circle circle)
            {
                ShapeType.Text = "Circle";

                shapeType = circle;
            }
            else if (_shape is Rectangle rectangle)
            {
                ShapeType.Text = "Rectangle";

                shapeType = rectangle;
            }
            else if (_shape is Triangle triangle)
            {
                ShapeType.Text = "Triangle";

                shapeType = triangle;
            }
            ShapeWidth.Text = shapeType.Width.ToString();
            ShapeHeight.Text = shapeType.Height.ToString();
            ShapeArea.Text = shapeType.CalculateArea().ToString();
            
        }
    }
}
