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
            ShapeType = new TextBox();
            label1 = new Label();
            label2 = new Label();
            ShapeArea = new TextBox();
            label3 = new Label();
            ShapeWidth = new TextBox();
            label4 = new Label();
            ShapeHeight = new TextBox();
            SuspendLayout();
            // 
            // ShapeType
            // 
            ShapeType.Location = new Point(12, 71);
            ShapeType.Name = "ShapeType";
            ShapeType.Size = new Size(100, 23);
            ShapeType.TabIndex = 0;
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
            // ShapeArea
            // 
            ShapeArea.Location = new Point(138, 71);
            ShapeArea.Name = "ShapeArea";
            ShapeArea.Size = new Size(100, 23);
            ShapeArea.TabIndex = 2;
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
            // ShapeWidth
            // 
            ShapeWidth.Location = new Point(12, 141);
            ShapeWidth.Name = "ShapeWidth";
            ShapeWidth.Size = new Size(100, 23);
            ShapeWidth.TabIndex = 4;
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
            // ShapeHeight
            // 
            ShapeHeight.Location = new Point(138, 141);
            ShapeHeight.Name = "ShapeHeight";
            ShapeHeight.Size = new Size(100, 23);
            ShapeHeight.TabIndex = 6;
            // 
            // ShapeDetailsScene
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(ShapeHeight);
            Controls.Add(label3);
            Controls.Add(ShapeWidth);
            Controls.Add(label2);
            Controls.Add(ShapeArea);
            Controls.Add(label1);
            Controls.Add(ShapeType);
            Name = "ShapeDetailsScene";
            Text = "ShapeDetailsScene";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox ShapeType;
        private Label label1;
        private Label label2;
        private TextBox ShapeArea;
        private Label label3;
        private TextBox ShapeWidth;
        private Label label4;
        private TextBox ShapeHeight;
    }
}