namespace PaintApp.View
{
    partial class CircleParams
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            circleWidthTextBox = new TextBox();
            submitCircleParams = new Button();
            errorLabel = new Label();
            circleHeightTextBox = new TextBox();
            label2 = new Label();
            button1 = new Button();
            colorDialog1 = new ColorDialog();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 13);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 0;
            label1.Text = "Enter width";
            // 
            // circleWidthTextBox
            // 
            circleWidthTextBox.Location = new Point(12, 31);
            circleWidthTextBox.Name = "circleWidthTextBox";
            circleWidthTextBox.Size = new Size(100, 23);
            circleWidthTextBox.TabIndex = 1;
            // 
            // submitCircleParams
            // 
            submitCircleParams.Location = new Point(166, 253);
            submitCircleParams.Name = "submitCircleParams";
            submitCircleParams.Size = new Size(75, 23);
            submitCircleParams.TabIndex = 2;
            submitCircleParams.Text = "OK";
            submitCircleParams.UseVisualStyleBackColor = true;
            submitCircleParams.Click += submitCircleParams_Click;
            // 
            // errorLabel
            // 
            errorLabel.AutoSize = true;
            errorLabel.ForeColor = Color.Red;
            errorLabel.Location = new Point(85, 235);
            errorLabel.Name = "errorLabel";
            errorLabel.Size = new Size(0, 15);
            errorLabel.TabIndex = 3;
            // 
            // circleHeightTextBox
            // 
            circleHeightTextBox.Location = new Point(304, 31);
            circleHeightTextBox.Name = "circleHeightTextBox";
            circleHeightTextBox.Size = new Size(100, 23);
            circleHeightTextBox.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(319, 13);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 4;
            label2.Text = "Enter height";
            // 
            // button1
            // 
            button1.Location = new Point(155, 105);
            button1.Name = "button1";
            button1.Size = new Size(105, 23);
            button1.TabIndex = 6;
            button1.Text = "Select color";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // CircleParams
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 288);
            Controls.Add(button1);
            Controls.Add(circleHeightTextBox);
            Controls.Add(label2);
            Controls.Add(errorLabel);
            Controls.Add(submitCircleParams);
            Controls.Add(circleWidthTextBox);
            Controls.Add(label1);
            MaximumSize = new Size(432, 327);
            MinimumSize = new Size(432, 327);
            Name = "CircleParams";
            Text = "CircleParams";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox circleWidthTextBox;
        private Button submitCircleParams;
        private Label errorLabel;
        private TextBox circleHeightTextBox;
        private Label label2;
        private Button button1;
        private ColorDialog colorDialog1;
    }
}