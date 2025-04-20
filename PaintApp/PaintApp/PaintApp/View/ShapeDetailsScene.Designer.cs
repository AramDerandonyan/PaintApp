namespace PaintApp.View
{
    partial class ShapeDetailsScene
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
            ShapeTypeText = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ShapeAreaText = new TextBox();
            label3 = new Label();
            ShapeWidthText = new TextBox();
            label4 = new Label();
            ShapeHeightText = new TextBox();
            SubmitBtn = new Button();
            colorDialog1 = new ColorDialog();
            SelectColorBtn = new Button();
            SuspendLayout();
            // 
            // ShapeTypeText
            // 
            ShapeTypeText.Location = new Point(12, 71);
            ShapeTypeText.Name = "ShapeTypeText";
            ShapeTypeText.Size = new Size(100, 23);
            ShapeTypeText.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 40);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 1;
            label1.Text = "Shape";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(169, 40);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 3;
            label2.Text = "Area";
            // 
            // ShapeAreaText
            // 
            ShapeAreaText.Location = new Point(138, 71);
            ShapeAreaText.Name = "ShapeAreaText";
            ShapeAreaText.Size = new Size(100, 23);
            ShapeAreaText.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 110);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 5;
            label3.Text = "Width";
            // 
            // ShapeWidthText
            // 
            ShapeWidthText.Location = new Point(12, 141);
            ShapeWidthText.Name = "ShapeWidthText";
            ShapeWidthText.Size = new Size(100, 23);
            ShapeWidthText.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(169, 110);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 7;
            label4.Text = "Height";
            // 
            // ShapeHeightText
            // 
            ShapeHeightText.Location = new Point(138, 141);
            ShapeHeightText.Name = "ShapeHeightText";
            ShapeHeightText.Size = new Size(100, 23);
            ShapeHeightText.TabIndex = 6;
            // 
            // SubmitBtn
            // 
            SubmitBtn.Location = new Point(713, 415);
            SubmitBtn.Name = "SubmitBtn";
            SubmitBtn.Size = new Size(75, 23);
            SubmitBtn.TabIndex = 8;
            SubmitBtn.Text = "Ok";
            SubmitBtn.UseVisualStyleBackColor = true;
            SubmitBtn.Click += SubmitBtn_Click;
            // 
            // SelectColorBtn
            // 
            SelectColorBtn.Location = new Point(618, 415);
            SelectColorBtn.Name = "SelectColorBtn";
            SelectColorBtn.Size = new Size(89, 23);
            SelectColorBtn.TabIndex = 9;
            SelectColorBtn.Text = "Select color";
            SelectColorBtn.UseVisualStyleBackColor = true;
            SelectColorBtn.Click += SelectColorBtn_Click;
            // 
            // ShapeDetailsScene
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(SelectColorBtn);
            Controls.Add(SubmitBtn);
            Controls.Add(label4);
            Controls.Add(ShapeHeightText);
            Controls.Add(label3);
            Controls.Add(ShapeWidthText);
            Controls.Add(label2);
            Controls.Add(ShapeAreaText);
            Controls.Add(label1);
            Controls.Add(ShapeTypeText);
            Name = "ShapeDetailsScene";
            Text = "ShapeDetailsScene";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ShapeTypeText;
        private Label label1;
        private Label label2;
        private TextBox ShapeAreaText;
        private Label label3;
        private TextBox ShapeWidthText;
        private Label label4;
        private TextBox ShapeHeightText;
        private Button SubmitBtn;
        private ColorDialog colorDialog1;
        private Button SelectColorBtn;
    }
}