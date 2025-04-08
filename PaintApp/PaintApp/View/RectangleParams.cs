using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PaintApp.Scenes
{
    public partial class RectangleParams : Form
    {
        public int width { get; private set; }
        public int height { get; private set; }
        public RectangleParams()
        {
            InitializeComponent();
        }

        private void RectangleParams_Load(object sender, EventArgs e)
        {

        }

        private void submitRectangleParams_Click(object sender, EventArgs e)
        {
            if (rectangleWidthTextBox.Text == "" || rectangleHeightTextBox.Text == "")
            {
                errorLabel.Text = "You've not entered values for height or width";
            }
            else
            {
                width = int.Parse(rectangleWidthTextBox.Text);
                height = int.Parse(rectangleHeightTextBox.Text);

                this.DialogResult = DialogResult.OK;
                this.Close();

            }
        }
    }
}
