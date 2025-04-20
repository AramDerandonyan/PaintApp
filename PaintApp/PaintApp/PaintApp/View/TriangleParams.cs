using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PaintApp.View
{
    public partial class TriangleParams : Form
    {
        public int width { get; private set; }
        public int height { get; private set; }
        public Color color { get; private set; }
        public TriangleParams()
        {
            InitializeComponent();
        }

        private void submitRectangleParams_Click(object sender, EventArgs e)
        {
            if (triangleWidthTextBox.Text == "" || triangleHeightTextBox.Text == "")
            {
                errorLabel.Text = "You've not entered values for height or width";
            }
            else
            {
                width = int.Parse(triangleWidthTextBox.Text);
                height = int.Parse(triangleHeightTextBox.Text);
                color = colorDialog1.Color;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void SelectColorBtn_Click(object sender, EventArgs e)
        {
            colorDialog1.ShowDialog();
        }
    }
}
