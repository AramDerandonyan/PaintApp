namespace PaintApp.Scenes
{
    partial class RectangleParams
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
            rectangleWidthTextBox = new TextBox();
            rectangleWidthLabel = new Label();
            rectangleHeightLabel = new Label();
            rectangleHeightTextBox = new TextBox();
            submitRectangleParams = new Button();
            errorLabel = new Label();
            colorDialog1 = new ColorDialog();
            SelectColorBtn = new Button();
            SuspendLayout();
            // 
            // rectangleWidthTextBox
            // 
            rectangleWidthTextBox.Location = new Point(12, 41);
            rectangleWidthTextBox.Name = "rectangleWidthTextBox";
            rectangleWidthTextBox.Size = new Size(100, 23);
            rectangleWidthTextBox.TabIndex = 0;
            // 
            // rectangleWidthLabel
            // 
            rectangleWidthLabel.AutoSize = true;
            rectangleWidthLabel.Location = new Point(27, 23);
            rectangleWidthLabel.Name = "rectangleWidthLabel";
            rectangleWidthLabel.Size = new Size(67, 15);
            rectangleWidthLabel.TabIndex = 1;
            rectangleWidthLabel.Text = "Enter width";
            // 
            // rectangleHeightLabel
            // 
            rectangleHeightLabel.AutoSize = true;
            rectangleHeightLabel.Location = new Point(319, 23);
            rectangleHeightLabel.Name = "rectangleHeightLabel";
            rectangleHeightLabel.Size = new Size(71, 15);
            rectangleHeightLabel.TabIndex = 3;
            rectangleHeightLabel.Text = "Enter height";
            // 
            // rectangleHeightTextBox
            // 
            rectangleHeightTextBox.Location = new Point(304, 41);
            rectangleHeightTextBox.Name = "rectangleHeightTextBox";
            rectangleHeightTextBox.Size = new Size(100, 23);
            rectangleHeightTextBox.TabIndex = 2;
            // 
            // submitRectangleParams
            // 
            submitRectangleParams.Location = new Point(169, 253);
            submitRectangleParams.Name = "submitRectangleParams";
            submitRectangleParams.Size = new Size(75, 23);
            submitRectangleParams.TabIndex = 4;
            submitRectangleParams.Text = "OK";
            submitRectangleParams.UseVisualStyleBackColor = true;
            submitRectangleParams.Click += submitRectangleParams_Click;
            // 
            // errorLabel
            // 
            errorLabel.AutoSize = true;
            errorLabel.ForeColor = Color.Red;
            errorLabel.Location = new Point(93, 235);
            errorLabel.Name = "errorLabel";
            errorLabel.Size = new Size(0, 15);
            errorLabel.TabIndex = 5;
            // 
            // SelectColorBtn
            // 
            SelectColorBtn.Location = new Point(155, 130);
            SelectColorBtn.Name = "SelectColorBtn";
            SelectColorBtn.Size = new Size(103, 23);
            SelectColorBtn.TabIndex = 6;
            SelectColorBtn.Text = "Select color";
            SelectColorBtn.UseVisualStyleBackColor = true;
            SelectColorBtn.Click += SelectColorBtn_Click;
            // 
            // RectangleParams
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 288);
            Controls.Add(SelectColorBtn);
            Controls.Add(errorLabel);
            Controls.Add(submitRectangleParams);
            Controls.Add(rectangleHeightLabel);
            Controls.Add(rectangleHeightTextBox);
            Controls.Add(rectangleWidthLabel);
            Controls.Add(rectangleWidthTextBox);
            MaximumSize = new Size(432, 327);
            MinimumSize = new Size(432, 327);
            Name = "RectangleParams";
            Text = "RectangleParams";
            Load += RectangleParams_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox rectangleWidthTextBox;
        private Label rectangleWidthLabel;
        private Label rectangleHeightLabel;
        private TextBox rectangleHeightTextBox;
        private Button submitRectangleParams;
        private Label errorLabel;
        private ColorDialog colorDialog1;
        private Button SelectColorBtn;
    }
}