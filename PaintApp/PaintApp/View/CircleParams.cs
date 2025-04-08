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
    public partial class CircleParams : Form
    {
        public int width { get; private set; }
        public int height { get; private set; }
        public CircleParams()
        {
            InitializeComponent();
        }

        private void submitCircleParams_Click(object sender, EventArgs e)
        {
            if (circleWidthTextBox.Text == "")
            {
                errorLabel.Text = "You've not entered values for height or width";
            }
            else
            {
                width = int.Parse(circleWidthTextBox.Text);
                height = int.Parse(circleHeightTextBox.Text);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
