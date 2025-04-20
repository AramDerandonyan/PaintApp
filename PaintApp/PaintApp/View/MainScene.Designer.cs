namespace PaintApp
{
    partial class MainScene
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainScene));
            rectangleBtn = new Button();
            circleBtn = new Button();
            clearBtn = new Button();
            button1 = new Button();
            triangleBtn = new Button();
            undoBtn = new Button();
            redoBtn = new Button();
            SaveBtn = new Button();
            loadBtn = new Button();
            shapeSummaryBtn = new Button();
            SuspendLayout();
            // 
            // rectangleBtn
            // 
            rectangleBtn.Location = new Point(713, 12);
            rectangleBtn.Name = "rectangleBtn";
            rectangleBtn.Size = new Size(75, 23);
            rectangleBtn.TabIndex = 0;
            rectangleBtn.Text = "Rectangle";
            rectangleBtn.UseVisualStyleBackColor = true;
            rectangleBtn.Click += rectangleBtn_Click;
            // 
            // circleBtn
            // 
            circleBtn.Location = new Point(713, 41);
            circleBtn.Name = "circleBtn";
            circleBtn.Size = new Size(75, 23);
            circleBtn.TabIndex = 1;
            circleBtn.Text = "Circle";
            circleBtn.UseVisualStyleBackColor = true;
            circleBtn.Click += circleBtn_Click;
            // 
            // clearBtn
            // 
            clearBtn.Location = new Point(713, 415);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(75, 23);
            clearBtn.TabIndex = 2;
            clearBtn.Text = "Clear";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(753, 105);
            button1.Name = "button1";
            button1.Size = new Size(35, 34);
            button1.TabIndex = 3;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // triangleBtn
            // 
            triangleBtn.Location = new Point(713, 70);
            triangleBtn.Name = "triangleBtn";
            triangleBtn.Size = new Size(75, 23);
            triangleBtn.TabIndex = 4;
            triangleBtn.Text = "Triangle";
            triangleBtn.UseVisualStyleBackColor = true;
            triangleBtn.Click += triangleBtn_Click;
            // 
            // undoBtn
            // 
            undoBtn.Location = new Point(535, 415);
            undoBtn.Name = "undoBtn";
            undoBtn.Size = new Size(75, 23);
            undoBtn.TabIndex = 5;
            undoBtn.Text = "Undo";
            undoBtn.UseVisualStyleBackColor = true;
            undoBtn.Click += undoBtn_Click;
            // 
            // redoBtn
            // 
            redoBtn.Location = new Point(616, 415);
            redoBtn.Name = "redoBtn";
            redoBtn.Size = new Size(75, 23);
            redoBtn.TabIndex = 6;
            redoBtn.Text = "Redo";
            redoBtn.UseVisualStyleBackColor = true;
            redoBtn.Click += redoBtn_Click;
            // 
            // SaveBtn
            // 
            SaveBtn.Location = new Point(535, 386);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(75, 23);
            SaveBtn.TabIndex = 7;
            SaveBtn.Text = "Save";
            SaveBtn.UseVisualStyleBackColor = true;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // loadBtn
            // 
            loadBtn.Location = new Point(616, 386);
            loadBtn.Name = "loadBtn";
            loadBtn.Size = new Size(75, 23);
            loadBtn.TabIndex = 8;
            loadBtn.Text = "Load";
            loadBtn.UseVisualStyleBackColor = true;
            loadBtn.Click += loadBtn_Click;
            // 
            // shapeSummaryBtn
            // 
            shapeSummaryBtn.Location = new Point(713, 386);
            shapeSummaryBtn.Name = "shapeSummaryBtn";
            shapeSummaryBtn.Size = new Size(75, 23);
            shapeSummaryBtn.TabIndex = 9;
            shapeSummaryBtn.Text = "Info";
            shapeSummaryBtn.UseVisualStyleBackColor = true;
            shapeSummaryBtn.Click += shapeSummaryBtn_Click;
            // 
            // MainScene
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(shapeSummaryBtn);
            Controls.Add(loadBtn);
            Controls.Add(SaveBtn);
            Controls.Add(redoBtn);
            Controls.Add(undoBtn);
            Controls.Add(triangleBtn);
            Controls.Add(button1);
            Controls.Add(clearBtn);
            Controls.Add(circleBtn);
            Controls.Add(rectangleBtn);
            MaximumSize = new Size(816, 489);
            MinimumSize = new Size(816, 489);
            Name = "MainScene";
            Text = "Form1";
            Load += Form1_Load;
            MouseClick += MainScene_MouseClick;
            MouseDown += MainScene_MouseDown_1;
            MouseMove += MainScene_MouseMove;
            MouseUp += MainScene_MouseUp;
            ResumeLayout(false);
        }

        #endregion

        private Button rectangleBtn;
        private Button circleBtn;
        private Button clearBtn;
        private Button button1;
        private Button triangleBtn;
        private Button undoBtn;
        private Button redoBtn;
        private Button SaveBtn;
        private Button loadBtn;
        private Button shapeSummaryBtn;
    }
}
