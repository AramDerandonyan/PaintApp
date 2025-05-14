using PaintApp.Models.Actions;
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
        public int ShapeWidth { get; private set; }
        public int ShapeHeight { get; private set; }
        public Color ShapeColor { get; private set; }
        public ShapeDetailsScene(Shape shape)
        {
            InitializeComponent();
            _shape = shape;
            LoadShapeDetails();
        }

        private void LoadShapeDetails()
        {
            Shape shapeType = _shape;
            ShapeColor = _shape.Color;
            colorDialog1.Color = _shape.Color;

            if (_shape is Circle circle)
            {
                ShapeTypeText.Text = "Circle";

                shapeType = circle;
            }
            else if (_shape is Rectangle rectangle)
            {
                ShapeTypeText.Text = "Rectangle";

                shapeType = rectangle;
            }
            else if (_shape is Triangle triangle)
            {
                ShapeTypeText.Text = "Triangle";

                shapeType = triangle;
            }
            ShapeWidthText.Text = shapeType.Width.ToString();
            ShapeHeightText.Text = shapeType.Height.ToString();
            ShapeAreaText.Text = shapeType.CalculateArea().ToString();

        }

        private void SubmitBtn_Click(object sender, EventArgs e)
        {
            ShapeWidth = int.Parse(ShapeWidthText.Text);
            ShapeHeight = int.Parse(ShapeHeightText.Text);


            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void SelectColorBtn_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                ShapeColor = colorDialog1.Color;
            }
        }
    }
}
