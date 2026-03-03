namespace VectorEditor
{
    partial class MainForm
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
            toolbarPanel = new FlowLayoutPanel();
            btnEllipse = new Button();
            btnRectangle = new Button();
            btnLine = new Button();
            btnDelete = new Button();
            btnFront = new Button();
            btnBack = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            btnColor = new Button();
            canvasPanel = new Panel();
            toolbarPanel.SuspendLayout();
            SuspendLayout();
            // 
            // toolbarPanel
            // 
            toolbarPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            toolbarPanel.BackColor = Color.FromArgb(215, 224, 223);
            toolbarPanel.Controls.Add(btnEllipse);
            toolbarPanel.Controls.Add(btnRectangle);
            toolbarPanel.Controls.Add(btnLine);
            toolbarPanel.Controls.Add(btnDelete);
            toolbarPanel.Controls.Add(btnFront);
            toolbarPanel.Controls.Add(btnBack);
            toolbarPanel.Controls.Add(btnSave);
            toolbarPanel.Controls.Add(btnLoad);
            toolbarPanel.Controls.Add(btnColor);
            toolbarPanel.Dock = DockStyle.Top;
            toolbarPanel.Location = new Point(0, 0);
            toolbarPanel.Name = "toolbarPanel";
            toolbarPanel.Padding = new Padding(5);
            toolbarPanel.Size = new Size(984, 60);
            toolbarPanel.TabIndex = 0;
            // 
            // btnEllipse
            // 
            btnEllipse.Dock = DockStyle.Top;
            btnEllipse.FlatStyle = FlatStyle.Flat;
            btnEllipse.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnEllipse.ForeColor = SystemColors.GrayText;
            btnEllipse.Location = new Point(8, 8);
            btnEllipse.Name = "btnEllipse";
            btnEllipse.Size = new Size(90, 32);
            btnEllipse.TabIndex = 1;
            btnEllipse.Text = "Ellipse";
            btnEllipse.UseVisualStyleBackColor = true;
            btnEllipse.Click += btnEllipse_Click;
            // 
            // btnRectangle
            // 
            btnRectangle.Dock = DockStyle.Top;
            btnRectangle.FlatStyle = FlatStyle.Flat;
            btnRectangle.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnRectangle.ForeColor = SystemColors.GrayText;
            btnRectangle.Location = new Point(104, 8);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(90, 32);
            btnRectangle.TabIndex = 0;
            btnRectangle.Text = "Rectangle";
            btnRectangle.UseVisualStyleBackColor = true;
            btnRectangle.Click += btnRectangle_Click;
            // 
            // btnLine
            // 
            btnLine.Dock = DockStyle.Top;
            btnLine.FlatStyle = FlatStyle.Flat;
            btnLine.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnLine.ForeColor = SystemColors.GrayText;
            btnLine.Location = new Point(200, 8);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(90, 32);
            btnLine.TabIndex = 2;
            btnLine.Text = "Line";
            btnLine.UseVisualStyleBackColor = true;
            btnLine.Click += btnLine_Click;
            // 
            // btnDelete
            // 
            btnDelete.Dock = DockStyle.Top;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnDelete.ForeColor = SystemColors.GrayText;
            btnDelete.Location = new Point(296, 8);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 32);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnFront
            // 
            btnFront.Dock = DockStyle.Top;
            btnFront.FlatStyle = FlatStyle.Flat;
            btnFront.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnFront.ForeColor = SystemColors.GrayText;
            btnFront.Location = new Point(392, 8);
            btnFront.Name = "btnFront";
            btnFront.Size = new Size(90, 32);
            btnFront.TabIndex = 4;
            btnFront.Text = "Bring Front";
            btnFront.UseVisualStyleBackColor = true;
            btnFront.Click += btnFront_Click;
            // 
            // btnBack
            // 
            btnBack.Dock = DockStyle.Top;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnBack.ForeColor = SystemColors.GrayText;
            btnBack.Location = new Point(488, 8);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(90, 32);
            btnBack.TabIndex = 5;
            btnBack.Text = "Send Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnSave
            // 
            btnSave.Dock = DockStyle.Top;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnSave.ForeColor = SystemColors.GrayText;
            btnSave.Location = new Point(584, 8);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 32);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Dock = DockStyle.Top;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnLoad.ForeColor = SystemColors.GrayText;
            btnLoad.Location = new Point(680, 8);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 32);
            btnLoad.TabIndex = 7;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnColor
            // 
            btnColor.Dock = DockStyle.Top;
            btnColor.FlatStyle = FlatStyle.Flat;
            btnColor.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            btnColor.ForeColor = SystemColors.GrayText;
            btnColor.Location = new Point(776, 8);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(90, 32);
            btnColor.TabIndex = 8;
            btnColor.Text = "Color";
            btnColor.UseVisualStyleBackColor = true;
            btnColor.Click += btnColor_Click;
            // 
            // canvasPanel
            // 
            canvasPanel.BackColor = Color.White;
            canvasPanel.BorderStyle = BorderStyle.FixedSingle;
            canvasPanel.Dock = DockStyle.Fill;
            canvasPanel.Location = new Point(0, 60);
            canvasPanel.Name = "canvasPanel";
            canvasPanel.Size = new Size(984, 601);
            canvasPanel.TabIndex = 1;
            canvasPanel.Paint += canvasPanel_Paint;
            canvasPanel.MouseDown += canvasPanel_MouseDown;
            canvasPanel.MouseMove += canvasPanel_MouseMove;
            canvasPanel.MouseUp += canvasPanel_MouseUp;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMargin = new Size(0, 45);
            AutoScrollMinSize = new Size(0, 45);
            ClientSize = new Size(984, 661);
            Controls.Add(canvasPanel);
            Controls.Add(toolbarPanel);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vector Editor";
            Load += MainForm_Load;
            toolbarPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel toolbarPanel;
        private Panel canvasPanel;
        private Button btnRectangle;
        private Button btnEllipse;
        private Button btnLine;
        private Button btnDelete;
        private Button btnFront;
        private Button btnBack;
        private Button btnSave;
        private Button btnLoad;
        private Button btnColor;
    }
}
