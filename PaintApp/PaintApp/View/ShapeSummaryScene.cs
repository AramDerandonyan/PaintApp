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
    public partial class ShapeSummaryScene : Form
    {
        private List<Shape> _shapes;

        public ShapeSummaryScene(List<Shape> shapes)
        {
            InitializeComponent();
            _shapes = shapes;
            LoadShapeData();
        }
        private void LoadShapeData()
        {
            var shapeData = _shapes.Select(shape => new
            {
                Type = shape is Rectangle ? "Rectangle" :
               shape is Circle ? "Circle" :
               shape is Triangle ? "Triangle" : "Unknown",
                Width = shape.Width,
                Height = shape.Height,
                Area = shape.CalculateArea(),
                Color = shape.Color.Name
            }).ToList();

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = shapeData;

            rectangleCountTextBox.Text = _shapes.OfType<Rectangle>().Count().ToString();
            circleCountTextBox.Text = _shapes.OfType<Circle>().Count().ToString();
            triangleCountTextBox.Text = _shapes.OfType<Triangle>().Count().ToString();

            dataGridView1.Columns["Type"].SortMode = DataGridViewColumnSortMode.Automatic;
            dataGridView1.Columns["Color"].SortMode = DataGridViewColumnSortMode.Automatic;
            dataGridView1.Columns["Area"].SortMode = DataGridViewColumnSortMode.Automatic;
        }

    }
}
