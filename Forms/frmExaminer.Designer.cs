namespace eLib.Forms
    {
    partial class frmExaminer
        {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose (bool disposing)
            {
            if (disposing && (components != null))
                {
                components.Dispose ();
                }
            base.Dispose (disposing);
            }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent ()
            {
            components = new System.ComponentModel.Container ();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle ();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle ();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle ();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager (typeof (frmExaminer));
            txtTest = new TextBox ();
            chkOptionsRTL = new CheckBox ();
            gridOptions = new DataGridView ();
            lblQuestion = new Label ();
            lblOptions = new Label ();
            chkTestRTL = new CheckBox ();
            progress1 = new ProgressBar ();
            panel2 = new Panel ();
            lblTime = new Label ();
            grid1 = new DataGridView ();
            Index = new DataGridViewTextBoxColumn ();
            Visited = new DataGridViewCheckBoxColumn ();
            Answered = new DataGridViewCheckBoxColumn ();
            Bookmarked = new DataGridViewCheckBoxColumn ();
            Revised = new DataGridViewCheckBoxColumn ();
            Objected = new DataGridViewCheckBoxColumn ();
            timer1 = new System.Windows.Forms.Timer (components);
            lblTrainingMode = new Label ();
            chkAutoAdvance = new CheckBox ();
            btnExit = new Button ();
            btnHelp = new Button ();
            ((System.ComponentModel.ISupportInitialize) gridOptions).BeginInit ();
            panel2.SuspendLayout ();
            ((System.ComponentModel.ISupportInitialize) grid1).BeginInit ();
            SuspendLayout ();
            // 
            // txtTest
            // 
            txtTest.BackColor = SystemColors.InactiveBorder;
            txtTest.BorderStyle = BorderStyle.None;
            txtTest.Enabled = false;
            txtTest.Font = new Font ("Segoe UI", 12F, FontStyle.Bold);
            txtTest.Location = new Point (8, 72);
            txtTest.Multiline = true;
            txtTest.Name = "txtTest";
            txtTest.Size = new Size (1023, 107);
            txtTest.TabIndex = 0;
            // 
            // chkOptionsRTL
            // 
            chkOptionsRTL.AutoSize = true;
            chkOptionsRTL.Location = new Point (985, 193);
            chkOptionsRTL.Name = "chkOptionsRTL";
            chkOptionsRTL.Size = new Size (44, 19);
            chkOptionsRTL.TabIndex = 13;
            chkOptionsRTL.Text = "RTL";
            chkOptionsRTL.UseVisualStyleBackColor = true;
            chkOptionsRTL.CheckedChanged += chkOptionsRTL_CheckedChanged;
            // 
            // gridOptions
            // 
            gridOptions.AllowUserToAddRows = false;
            gridOptions.AllowUserToDeleteRows = false;
            gridOptions.AllowUserToResizeColumns = false;
            gridOptions.AllowUserToResizeRows = false;
            gridOptions.BackgroundColor = Color.FromArgb (  246,   246,   246);
            gridOptions.BorderStyle = BorderStyle.None;
            gridOptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridOptions.ColumnHeadersVisible = false;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb (  246,   246,   246);
            dataGridViewCellStyle1.Font = new Font ("Segoe UI", 11F);
            dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ControlLight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            gridOptions.DefaultCellStyle = dataGridViewCellStyle1;
            gridOptions.EditMode = DataGridViewEditMode.EditProgrammatically;
            gridOptions.GridColor = Color.FromArgb (  246,   246,   246);
            gridOptions.Location = new Point (8, 214);
            gridOptions.Name = "gridOptions";
            gridOptions.RowHeadersVisible = false;
            dataGridViewCellStyle2.BackColor = Color.FromArgb (  246,   246,   246);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle2.SelectionForeColor = Color.IndianRed;
            gridOptions.RowsDefaultCellStyle = dataGridViewCellStyle2;
            gridOptions.Size = new Size (1023, 209);
            gridOptions.TabIndex = 6;
            gridOptions.CellDoubleClick += gridOptions_CellDoubleClick;
            // 
            // lblQuestion
            // 
            lblQuestion.Font = new Font ("Segoe UI", 11F, FontStyle.Bold);
            lblQuestion.ForeColor = Color.IndianRed;
            lblQuestion.Location = new Point (453, 49);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size (131, 20);
            lblQuestion.TabIndex = 1;
            lblQuestion.Text = "Q";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOptions
            // 
            lblOptions.BackColor = Color.Transparent;
            lblOptions.Font = new Font ("Segoe UI", 11F);
            lblOptions.ForeColor = SystemColors.ActiveCaptionText;
            lblOptions.Location = new Point (327, 190);
            lblOptions.Name = "lblOptions";
            lblOptions.Size = new Size (384, 20);
            lblOptions.TabIndex = 7;
            lblOptions.Text = "Options";
            lblOptions.TextAlign = ContentAlignment.MiddleCenter;
            lblOptions.Click += lblOptions_Click;
            // 
            // chkTestRTL
            // 
            chkTestRTL.AutoSize = true;
            chkTestRTL.Location = new Point (985, 49);
            chkTestRTL.Name = "chkTestRTL";
            chkTestRTL.Size = new Size (44, 19);
            chkTestRTL.TabIndex = 12;
            chkTestRTL.Text = "RTL";
            chkTestRTL.UseVisualStyleBackColor = true;
            chkTestRTL.CheckedChanged += chkTestRTL_CheckedChanged;
            // 
            // progress1
            // 
            progress1.Location = new Point (8, 436);
            progress1.Maximum = 20;
            progress1.Name = "progress1";
            progress1.Size = new Size (1023, 10);
            progress1.Step = 1;
            progress1.TabIndex = 15;
            // 
            // panel2
            // 
            panel2.Controls.Add (lblTime);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point (0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size (1027, 30);
            panel2.TabIndex = 13;
            // 
            // lblTime
            // 
            lblTime.BackColor = Color.FromArgb (  250,   250,   250);
            lblTime.Dock = DockStyle.Fill;
            lblTime.Font = new Font ("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point,  0);
            lblTime.ForeColor = SystemColors.ActiveCaptionText;
            lblTime.Location = new Point (0, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size (1027, 30);
            lblTime.TabIndex = 12;
            lblTime.Text = "-- : --";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grid1
            // 
            grid1.AllowUserToAddRows = false;
            grid1.AllowUserToDeleteRows = false;
            grid1.AllowUserToOrderColumns = true;
            grid1.AllowUserToResizeColumns = false;
            grid1.AllowUserToResizeRows = false;
            grid1.BackgroundColor = Color.WhiteSmoke;
            grid1.BorderStyle = BorderStyle.None;
            grid1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid1.Columns.AddRange (new DataGridViewColumn [] { Index, Visited, Answered, Bookmarked, Revised, Objected });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle3.Font = new Font ("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle3.SelectionForeColor = Color.IndianRed;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            grid1.DefaultCellStyle = dataGridViewCellStyle3;
            grid1.Dock = DockStyle.Right;
            grid1.EditMode = DataGridViewEditMode.EditProgrammatically;
            grid1.GridColor = Color.LightGray;
            grid1.Location = new Point (1027, 0);
            grid1.Name = "grid1";
            grid1.RowHeadersVisible = false;
            grid1.Size = new Size (165, 491);
            grid1.TabIndex = 16;
            grid1.CellClick += grid1_CellClick;
            grid1.CellDoubleClick += grid1_CellDoubleClick;
            // 
            // Index
            // 
            Index.FillWeight = 50F;
            Index.HeaderText = "Test";
            Index.Name = "Index";
            Index.Width = 50;
            // 
            // Visited
            // 
            Visited.FillWeight = 30F;
            Visited.HeaderText = "vis";
            Visited.Name = "Visited";
            Visited.Width = 30;
            // 
            // Answered
            // 
            Answered.FillWeight = 30F;
            Answered.HeaderText = "ans";
            Answered.Name = "Answered";
            Answered.Width = 30;
            // 
            // Bookmarked
            // 
            Bookmarked.FillWeight = 30F;
            Bookmarked.HeaderText = "bk";
            Bookmarked.Name = "Bookmarked";
            Bookmarked.Width = 30;
            // 
            // Revised
            // 
            Revised.FillWeight = 30F;
            Revised.HeaderText = "rev";
            Revised.Name = "Revised";
            Revised.Visible = false;
            Revised.Width = 30;
            // 
            // Objected
            // 
            Objected.FillWeight = 30F;
            Objected.HeaderText = "obj";
            Objected.Name = "Objected";
            Objected.Visible = false;
            Objected.Width = 30;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // lblTrainingMode
            // 
            lblTrainingMode.BackColor = Color.LightCoral;
            lblTrainingMode.Font = new Font ("Segoe UI", 10F);
            lblTrainingMode.ForeColor = SystemColors.ButtonHighlight;
            lblTrainingMode.Location = new Point (8, 33);
            lblTrainingMode.Name = "lblTrainingMode";
            lblTrainingMode.Size = new Size (150, 18);
            lblTrainingMode.TabIndex = 17;
            lblTrainingMode.Text = "Training Mode";
            lblTrainingMode.TextAlign = ContentAlignment.MiddleCenter;
            lblTrainingMode.Visible = false;
            // 
            // chkAutoAdvance
            // 
            chkAutoAdvance.AutoSize = true;
            chkAutoAdvance.Checked = true;
            chkAutoAdvance.CheckState = CheckState.Checked;
            chkAutoAdvance.Location = new Point (8, 460);
            chkAutoAdvance.Name = "chkAutoAdvance";
            chkAutoAdvance.Size = new Size (97, 19);
            chkAutoAdvance.TabIndex = 18;
            chkAutoAdvance.Text = "auto advance";
            chkAutoAdvance.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.ForeColor = Color.IndianRed;
            btnExit.Location = new Point (431, 460);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size (172, 23);
            btnExit.TabIndex = 19;
            btnExit.TabStop = false;
            btnExit.Text = "Finish and Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnHelp
            // 
            btnHelp.ForeColor = Color.Black;
            btnHelp.Location = new Point (967, 457);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new Size (64, 23);
            btnHelp.TabIndex = 20;
            btnHelp.TabStop = false;
            btnHelp.Text = "Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // frmExaminer
            // 
            AutoScaleDimensions = new SizeF (7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size (1192, 491);
            ControlBox = false;
            Controls.Add (btnHelp);
            Controls.Add (btnExit);
            Controls.Add (chkAutoAdvance);
            Controls.Add (lblTrainingMode);
            Controls.Add (panel2);
            Controls.Add (progress1);
            Controls.Add (chkOptionsRTL);
            Controls.Add (gridOptions);
            Controls.Add (lblQuestion);
            Controls.Add (txtTest);
            Controls.Add (lblOptions);
            Controls.Add (chkTestRTL);
            Controls.Add (grid1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon) resources.GetObject ("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmExaminer";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Examiner";
            Load += frmTest_Load;
            ((System.ComponentModel.ISupportInitialize) gridOptions).EndInit ();
            panel2.ResumeLayout (false);
            ((System.ComponentModel.ISupportInitialize) grid1).EndInit ();
            ResumeLayout (false);
            PerformLayout ();
            }

        #endregion

        private System.Windows.Forms.TextBox txtTest;
        private System.Windows.Forms.DataGridView gridOptions;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Label lblOptions;
        private System.Windows.Forms.CheckBox chkOptionsRTL;
        private System.Windows.Forms.CheckBox chkTestRTL;
        private ProgressBar progress1;
        private Panel panel2;
        private Label lblTime;
        private DataGridView grid1;
        private System.Windows.Forms.Timer timer1;
        private Label lblTrainingMode;
        private CheckBox chkAutoAdvance;
        private DataGridViewTextBoxColumn Index;
        private DataGridViewCheckBoxColumn Visited;
        private DataGridViewCheckBoxColumn Answered;
        private DataGridViewCheckBoxColumn Bookmarked;
        private DataGridViewCheckBoxColumn Revised;
        private DataGridViewCheckBoxColumn Objected;
        private Button btnExit;
        private Button btnHelp;
        }
    }