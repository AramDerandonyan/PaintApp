namespace PaintApp.View
{
    partial class TriangleParams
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
            widthLabel = new Label();
            heightLabel = new Label();
            triangleWidthTextBox = new TextBox();
            triangleHeightTextBox = new TextBox();
            submitRectangleParams = new Button();
            errorLabel = new Label();
            SelectColorBtn = new Button();
            colorDialog1 = new ColorDialog();
            SuspendLayout();
            // 
            // widthLabel
            // 
            widthLabel.AutoSize = true;
            widthLabel.Location = new Point(28, 9);
            widthLabel.Name = "widthLabel";
            widthLabel.Size = new Size(67, 15);
            widthLabel.TabIndex = 0;
            widthLabel.Text = "Enter width";
            // 
            // heightLabel
            // 
            heightLabel.AutoSize = true;
            heightLabel.Location = new Point(294, 9);
            heightLabel.Name = "heightLabel";
            heightLabel.Size = new Size(71, 15);
            heightLabel.TabIndex = 1;
            heightLabel.Text = "Enter height";
            // 
            // triangleWidthTextBox
            // 
            triangleWidthTextBox.Location = new Point(12, 27);
            triangleWidthTextBox.Name = "triangleWidthTextBox";
            triangleWidthTextBox.Size = new Size(100, 23);
            triangleWidthTextBox.TabIndex = 2;
            // 
            // triangleHeightTextBox
            // 
            triangleHeightTextBox.Location = new Point(279, 27);
            triangleHeightTextBox.Name = "triangleHeightTextBox";
            triangleHeightTextBox.Size = new Size(100, 23);
            triangleHeightTextBox.TabIndex = 3;
            // 
            // submitRectangleParams
            // 
            submitRectangleParams.Location = new Point(167, 253);
            submitRectangleParams.Name = "submitRectangleParams";
            submitRectangleParams.Size = new Size(75, 23);
            submitRectangleParams.TabIndex = 5;
            submitRectangleParams.Text = "OK";
            submitRectangleParams.UseVisualStyleBackColor = true;
            submitRectangleParams.Click += submitRectangleParams_Click;
            // 
            // errorLabel
            // 
            errorLabel.AutoSize = true;
            errorLabel.ForeColor = Color.Red;
            errorLabel.Location = new Point(86, 235);
            errorLabel.Name = "errorLabel";
            errorLabel.Size = new Size(0, 15);
            errorLabel.TabIndex = 6;
            // 
            // SelectColorBtn
            // 
            SelectColorBtn.Location = new Point(157, 132);
            SelectColorBtn.Name = "SelectColorBtn";
            SelectColorBtn.Size = new Size(96, 23);
            SelectColorBtn.TabIndex = 7;
            SelectColorBtn.Text = "Select color";
            SelectColorBtn.UseVisualStyleBackColor = true;
            SelectColorBtn.Click += SelectColorBtn_Click;
            // 
            // TriangleParams
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 288);
            Controls.Add(SelectColorBtn);
            Controls.Add(errorLabel);
            Controls.Add(submitRectangleParams);
            Controls.Add(triangleHeightTextBox);
            Controls.Add(triangleWidthTextBox);
            Controls.Add(heightLabel);
            Controls.Add(widthLabel);
            MaximumSize = new Size(432, 327);
            MinimumSize = new Size(432, 327);
            Name = "TriangleParams";
            Text = "TriangleParams";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label widthLabel;
        private Label heightLabel;
        private TextBox triangleWidthTextBox;
        private TextBox triangleHeightTextBox;
        private Button submitRectangleParams;
        private Label errorLabel;
        private Button SelectColorBtn;
        private ColorDialog colorDialog1;
    }
}