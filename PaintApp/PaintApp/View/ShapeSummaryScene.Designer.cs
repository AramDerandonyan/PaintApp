namespace PaintApp.View
{
    partial class ShapeSummaryScene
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
            dataGridView1 = new DataGridView();
            Type = new DataGridViewTextBoxColumn();
            shapeWidth = new DataGridViewTextBoxColumn();
            shapeHeight = new DataGridViewTextBoxColumn();
            area = new DataGridViewTextBoxColumn();
            rectangleCountTextBox = new TextBox();
            circleCountTextBox = new TextBox();
            triangleCountTextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Type, shapeWidth, shapeHeight, area });
            dataGridView1.Location = new Point(82, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(543, 311);
            dataGridView1.TabIndex = 0;
            // 
            // Type
            // 
            Type.DataPropertyName = "Type";
            Type.HeaderText = "Shape type";
            Type.Name = "Type";
            // 
            // shapeWidth
            // 
            shapeWidth.DataPropertyName = "Width";
            shapeWidth.HeaderText = "Width";
            shapeWidth.Name = "shapeWidth";
            // 
            // shapeHeight
            // 
            shapeHeight.DataPropertyName = "Height";
            shapeHeight.HeaderText = "Height";
            shapeHeight.Name = "shapeHeight";
            // 
            // area
            // 
            area.DataPropertyName = "Area";
            area.HeaderText = "Area";
            area.Name = "area";
            // 
            // rectangleCountTextBox
            // 
            rectangleCountTextBox.Location = new Point(667, 38);
            rectangleCountTextBox.Name = "rectangleCountTextBox";
            rectangleCountTextBox.Size = new Size(20, 23);
            rectangleCountTextBox.TabIndex = 1;
            // 
            // circleCountTextBox
            // 
            circleCountTextBox.Location = new Point(667, 78);
            circleCountTextBox.Name = "circleCountTextBox";
            circleCountTextBox.Size = new Size(20, 23);
            circleCountTextBox.TabIndex = 2;
            // 
            // triangleCountTextBox
            // 
            triangleCountTextBox.Location = new Point(667, 122);
            triangleCountTextBox.Name = "triangleCountTextBox";
            triangleCountTextBox.Size = new Size(20, 23);
            triangleCountTextBox.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(693, 41);
            label1.Name = "label1";
            label1.Size = new Size(93, 15);
            label1.TabIndex = 4;
            label1.Text = "Rectangle count";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(695, 81);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 5;
            label2.Text = "Circle count";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(695, 125);
            label3.Name = "label3";
            label3.Size = new Size(82, 15);
            label3.TabIndex = 6;
            label3.Text = "Triangle count";
            // 
            // ShapeSummaryScene
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(triangleCountTextBox);
            Controls.Add(circleCountTextBox);
            Controls.Add(rectangleCountTextBox);
            Controls.Add(dataGridView1);
            Name = "ShapeSummaryScene";
            Text = "ShapeSummaryScene";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox rectangleCountTextBox;
        private TextBox circleCountTextBox;
        private TextBox triangleCountTextBox;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn shapeWidth;
        private DataGridViewTextBoxColumn shapeHeight;
        private DataGridViewTextBoxColumn area;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}