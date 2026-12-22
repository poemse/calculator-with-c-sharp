namespace WindowsFormsApp1
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.displayPanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblHistory = new System.Windows.Forms.Label();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.TableLayoutPanel();
            this.btnMod = new System.Windows.Forms.Button();
            this.btnPercent = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDigit7 = new System.Windows.Forms.Button();
            this.btnDigit8 = new System.Windows.Forms.Button();
            this.btnDigit9 = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnDigit4 = new System.Windows.Forms.Button();
            this.btnDigit5 = new System.Windows.Forms.Button();
            this.btnDigit6 = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnDigit1 = new System.Windows.Forms.Button();
            this.btnDigit2 = new System.Windows.Forms.Button();
            this.btnDigit3 = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDigit0 = new System.Windows.Forms.Button();
            this.btnDecimal = new System.Windows.Forms.Button();
            this.btnEquals = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.root.SuspendLayout();
            this.displayPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.displayPanel, 0, 0);
            this.root.Controls.Add(this.buttonPanel, 0, 1);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.root.RowCount = 2;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Size = new System.Drawing.Size(360, 560);
            this.root.TabIndex = 0;
            // 
            // displayPanel
            // 
            this.displayPanel.ColumnCount = 1;
            this.displayPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.displayPanel.Controls.Add(this.lblHistory, 0, 0);
            this.displayPanel.Controls.Add(this.lblDisplay, 0, 1);
            this.displayPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.displayPanel.Location = new System.Drawing.Point(12, 12);
            this.displayPanel.Name = "displayPanel";
            this.displayPanel.RowCount = 2;
            this.displayPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.displayPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.displayPanel.Size = new System.Drawing.Size(336, 96);
            this.displayPanel.TabIndex = 0;
            // 
            // lblHistory
            // 
            this.lblHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.TabIndex = 0;
            this.lblHistory.Text = "";
            this.lblHistory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDisplay
            // 
            this.lblDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDisplay.Name = "lblDisplay";
            this.lblDisplay.TabIndex = 1;
            this.lblDisplay.Text = "0";
            this.lblDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDisplay.UseMnemonic = false;
            // 
            // buttonPanel
            // 
            this.buttonPanel.ColumnCount = 4;
            this.buttonPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.buttonPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.buttonPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.buttonPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.buttonPanel.Controls.Add(this.btnMod, 0, 0);
            this.buttonPanel.Controls.Add(this.btnPercent, 1, 0);
            this.buttonPanel.Controls.Add(this.btnSave, 2, 0);
            this.buttonPanel.Controls.Add(this.btnClear, 3, 0);
            this.buttonPanel.Controls.Add(this.btnDigit7, 0, 1);
            this.buttonPanel.Controls.Add(this.btnDigit8, 1, 1);
            this.buttonPanel.Controls.Add(this.btnDigit9, 2, 1);
            this.buttonPanel.Controls.Add(this.btnMultiply, 3, 1);
            this.buttonPanel.Controls.Add(this.btnDigit4, 0, 2);
            this.buttonPanel.Controls.Add(this.btnDigit5, 1, 2);
            this.buttonPanel.Controls.Add(this.btnDigit6, 2, 2);
            this.buttonPanel.Controls.Add(this.btnSubtract, 3, 2);
            this.buttonPanel.Controls.Add(this.btnDigit1, 0, 3);
            this.buttonPanel.Controls.Add(this.btnDigit2, 1, 3);
            this.buttonPanel.Controls.Add(this.btnDigit3, 2, 3);
            this.buttonPanel.Controls.Add(this.btnAdd, 3, 3);
            this.buttonPanel.Controls.Add(this.btnDigit0, 0, 4);
            this.buttonPanel.Controls.Add(this.btnDecimal, 1, 4);
            this.buttonPanel.Controls.Add(this.btnEquals, 2, 4);
            this.buttonPanel.Controls.Add(this.btnDivide, 3, 4);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.Location = new System.Drawing.Point(12, 108);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.RowCount = 5;
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.buttonPanel.Size = new System.Drawing.Size(336, 440);
            this.buttonPanel.TabIndex = 1;
            // 
            // buttons (Dock=Fill, small margin for gaps; styling applied in code)
            // 
            this.InitButton(this.btnMod, "MOD", 0, 0);
            this.InitButton(this.btnPercent, "%", 1, 0);
            this.InitButton(this.btnSave, "S", 2, 0);
            this.InitButton(this.btnClear, "C", 3, 0);
            this.InitButton(this.btnDigit7, "7", 0, 1);
            this.InitButton(this.btnDigit8, "8", 1, 1);
            this.InitButton(this.btnDigit9, "9", 2, 1);
            this.InitButton(this.btnMultiply, "\u00D7", 3, 1);
            this.InitButton(this.btnDigit4, "4", 0, 2);
            this.InitButton(this.btnDigit5, "5", 1, 2);
            this.InitButton(this.btnDigit6, "6", 2, 2);
            this.InitButton(this.btnSubtract, "\u2212", 3, 2);
            this.InitButton(this.btnDigit1, "1", 0, 3);
            this.InitButton(this.btnDigit2, "2", 1, 3);
            this.InitButton(this.btnDigit3, "3", 2, 3);
            this.InitButton(this.btnAdd, "+", 3, 3);
            this.InitButton(this.btnDigit0, "0", 0, 4);
            this.InitButton(this.btnDecimal, ".", 1, 4);
            this.InitButton(this.btnEquals, "=", 2, 4);
            this.InitButton(this.btnDivide, "\u00F7", 3, 4);
            //
            // event wiring
            //
            this.btnDigit0.Click += new System.EventHandler(this.btnDigit0_Click);
            this.btnDigit1.Click += new System.EventHandler(this.btnDigit1_Click);
            this.btnDigit2.Click += new System.EventHandler(this.btnDigit2_Click);
            this.btnDigit3.Click += new System.EventHandler(this.btnDigit3_Click);
            this.btnDigit4.Click += new System.EventHandler(this.btnDigit4_Click);
            this.btnDigit5.Click += new System.EventHandler(this.btnDigit5_Click);
            this.btnDigit6.Click += new System.EventHandler(this.btnDigit6_Click);
            this.btnDigit7.Click += new System.EventHandler(this.btnDigit7_Click);
            this.btnDigit8.Click += new System.EventHandler(this.btnDigit8_Click);
            this.btnDigit9.Click += new System.EventHandler(this.btnDigit9_Click);
            this.btnDecimal.Click += new System.EventHandler(this.btnDecimal_Click);
            this.btnEquals.Click += new System.EventHandler(this.btnEquals_Click);
            this.btnDivide.Click += new System.EventHandler(this.btnDivide_Click);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnSubtract.Click += new System.EventHandler(this.btnSubtract_Click);
            this.btnMultiply.Click += new System.EventHandler(this.btnMultiply_Click);
            this.btnMod.Click += new System.EventHandler(this.btnMod_Click);
            this.btnPercent.Click += new System.EventHandler(this.btnPercent_Click);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 560);
            this.Controls.Add(this.root);
            this.MinimumSize = new System.Drawing.Size(300, 460);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculator";
            this.root.ResumeLayout(false);
            this.displayPanel.ResumeLayout(false);
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void InitButton(System.Windows.Forms.Button b, string text, int col, int row)
        {
            b.Text = text;
            b.Dock = System.Windows.Forms.DockStyle.Fill;
            b.Margin = new System.Windows.Forms.Padding(3);
            b.UseVisualStyleBackColor = true;
            b.TabStop = false;
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.TableLayoutPanel displayPanel;
        private System.Windows.Forms.TableLayoutPanel buttonPanel;
        private System.Windows.Forms.Button btnDigit0;
        private System.Windows.Forms.Button btnDecimal;
        private System.Windows.Forms.Button btnEquals;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btnDigit1;
        private System.Windows.Forms.Button btnDigit2;
        private System.Windows.Forms.Button btnDigit3;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDigit4;
        private System.Windows.Forms.Button btnDigit5;
        private System.Windows.Forms.Button btnDigit6;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnDigit7;
        private System.Windows.Forms.Button btnDigit8;
        private System.Windows.Forms.Button btnDigit9;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.Button btnMod;
        private System.Windows.Forms.Button btnPercent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblHistory;
    }
}
