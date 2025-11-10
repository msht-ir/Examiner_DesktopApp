using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace eLib
    {
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated ()]
    public partial class frmAbout : Form
        {

        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode ()]
        protected override void Dispose (bool disposing)
            {
            try
                {
                if (disposing && components is not null)
                    {
                    components.Dispose ();
                    }
                }
            finally
                {
                base.Dispose (disposing);
                }
            }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough ()]
        private void InitializeComponent ()
            {
            components = new System.ComponentModel.Container ();
            Label2 = new Label ();
            lstExams = new ListBox ();
            panel1 = new Panel ();
            lblExit = new Label ();
            cboLanguage = new ComboBox ();
            btnSelect = new Button ();
            contextMenuStrip1 = new ContextMenuStrip (components);
            Menu_MyRecord = new ToolStripMenuItem ();
            toolStripMenuItem1 = new ToolStripSeparator ();
            Menu_Exit = new ToolStripMenuItem ();
            progress1 = new ProgressBar ();
            panel1.SuspendLayout ();
            contextMenuStrip1.SuspendLayout ();
            SuspendLayout ();
            // 
            // Label2
            // 
            Label2.BackColor = Color.FromArgb (  234,   234,   234);
            Label2.Dock = DockStyle.Top;
            Label2.Font = new Font ("Courier New", 32.75F);
            Label2.ForeColor = Color.IndianRed;
            Label2.Location = new Point (0, 0);
            Label2.Name = "Label2";
            Label2.RightToLeft = RightToLeft.No;
            Label2.Size = new Size (772, 88);
            Label2.TabIndex = 1;
            Label2.Text = "Examiner";
            Label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lstExams
            // 
            lstExams.BackColor = Color.FromArgb (  250,   250,   250);
            lstExams.Font = new Font ("Segoe UI", 11F);
            lstExams.FormattingEnabled = true;
            lstExams.ItemHeight = 20;
            lstExams.Location = new Point (113, 142);
            lstExams.Name = "lstExams";
            lstExams.Size = new Size (548, 164);
            lstExams.TabIndex = 9;
            lstExams.DoubleClick += lstExams_DoubleClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add (lblExit);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point (0, 383);
            panel1.Name = "panel1";
            panel1.Size = new Size (772, 18);
            panel1.TabIndex = 12;
            // 
            // lblExit
            // 
            lblExit.BackColor = Color.LightCoral;
            lblExit.Dock = DockStyle.Bottom;
            lblExit.Font = new Font ("Consolas", 10F, FontStyle.Bold);
            lblExit.ForeColor = Color.White;
            lblExit.Location = new Point (0, 0);
            lblExit.Name = "lblExit";
            lblExit.Size = new Size (772, 18);
            lblExit.TabIndex = 13;
            lblExit.Text = "Exit";
            lblExit.TextAlign = ContentAlignment.MiddleCenter;
            lblExit.Click += lblExit_Click;
            // 
            // cboLanguage
            // 
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Items.AddRange (new object [] { "English", "فارسي" });
            cboLanguage.Location = new Point (328, 102);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size (121, 23);
            cboLanguage.TabIndex = 13;
            cboLanguage.SelectedIndexChanged += cboLanguage_SelectedIndexChanged;
            // 
            // btnSelect
            // 
            btnSelect.BackColor = Color.DarkSeaGreen;
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.Font = new Font ("Consolas", 10F, FontStyle.Bold);
            btnSelect.ForeColor = SystemColors.HighlightText;
            btnSelect.Location = new Point (288, 319);
            btnSelect.Margin = new Padding (0);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size (199, 28);
            btnSelect.TabIndex = 14;
            btnSelect.Text = "Select and Start";
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange (new ToolStripItem [] { Menu_MyRecord, toolStripMenuItem1, Menu_Exit });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size (132, 54);
            // 
            // Menu_MyRecord
            // 
            Menu_MyRecord.Name = "Menu_MyRecord";
            Menu_MyRecord.Size = new Size (131, 22);
            Menu_MyRecord.Text = "My Record";
            Menu_MyRecord.Click += Menu_MyRecord_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size (128, 6);
            // 
            // Menu_Exit
            // 
            Menu_Exit.ForeColor = Color.IndianRed;
            Menu_Exit.Name = "Menu_Exit";
            Menu_Exit.Size = new Size (131, 22);
            Menu_Exit.Text = "Exit";
            Menu_Exit.Click += Menu_Exit_Click;
            // 
            // progress1
            // 
            progress1.ForeColor = Color.IndianRed;
            progress1.Location = new Point (288, 350);
            progress1.Maximum = 20;
            progress1.Name = "progress1";
            progress1.Size = new Size (199, 10);
            progress1.Step = 1;
            progress1.TabIndex = 16;
            progress1.Visible = false;
            // 
            // frmAbout
            // 
            AutoScaleDimensions = new SizeF (7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb (  253,   253,   253);
            ClientSize = new Size (772, 401);
            ContextMenuStrip = contextMenuStrip1;
            ControlBox = false;
            Controls.Add (progress1);
            Controls.Add (btnSelect);
            Controls.Add (cboLanguage);
            Controls.Add (panel1);
            Controls.Add (lstExams);
            Controls.Add (Label2);
            ForeColor = Color.Navy;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAbout";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "-";
            Load += frmAbout_Load;
            panel1.ResumeLayout (false);
            contextMenuStrip1.ResumeLayout (false);
            ResumeLayout (false);
            }

        private Label Label2;
        private ListBox lstExams;
        private Panel panel1;
        private Label lblExit;
        private ComboBox cboLanguage;
        private Button btnSelect;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem Menu_MyRecord;
        private ToolStripSeparator toolStripMenuItem1;
        private ToolStripMenuItem Menu_Exit;
        private ProgressBar progress1;
        }
    }