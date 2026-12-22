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
            this.outer = new System.Windows.Forms.TableLayoutPanel();
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.displayPanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblHistory = new System.Windows.Forms.Label();
            this.lblDisplay = new System.Windows.Forms.Label();
            this.buttonPanel = new System.Windows.Forms.TableLayoutPanel();
            this.btnPercent = new System.Windows.Forms.Button();
            this.btnCE = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnMod = new System.Windows.Forms.Button();
            this.btnSign = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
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
            this.memoryPanel = new System.Windows.Forms.TableLayoutPanel();
            this.memoryHeader = new System.Windows.Forms.Label();
            this.memoryFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.outer.SuspendLayout();
            this.root.SuspendLayout();
            this.displayPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.memoryPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // outer
            // 
            this.outer.ColumnCount = 2;
            this.outer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 384F));
            this.outer.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.outer.Controls.Add(this.root, 0, 0);
            this.outer.Controls.Add(this.memoryPanel, 1, 0);
            this.outer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.outer.Location = new System.Drawing.Point(0, 0);
            this.outer.Name = "outer";
            this.outer.RowCount = 1;
            this.outer.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.outer.Size = new System.Drawing.Size(600, 560);
            this.outer.TabIndex = 0;
            // 
            // root
            // 
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.displayPanel, 0, 0);
            this.root.Controls.Add(this.buttonPanel, 0, 1);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);
            this.root.RowCount = 2;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.TabIndex = 0;
            // 
            // displayPanel
            // 
            this.displayPanel.ColumnCount = 1;
            this.displayPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.displayPanel.Controls.Add(this.lblHistory, 0, 0);
            this.displayPanel.Controls.Add(this.lblDisplay, 0, 1);
            this.displayPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.displayPanel.Name = "displayPanel";
            this.displayPanel.RowCount = 2;
            this.displayPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.displayPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.displayPanel.TabIndex = 0;
            // 
            // lblHistory
            // 
            this.lblHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHistory.Name = "lblHistory";
            this.lblHistory.Text = "";
            this.lblHistory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDisplay
            // 
            this.lblDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDisplay.Name = "lblDisplay";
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
            this.buttonPanel.Controls.Add(this.btnPercent, 0, 0);
            this.buttonPanel.Controls.Add(this.btnCE, 1, 0);
            this.buttonPanel.Controls.Add(this.btnClear, 2, 0);
            this.buttonPanel.Controls.Add(this.btnBack, 3, 0);
            this.buttonPanel.Controls.Add(this.btnMod, 0, 1);
            this.buttonPanel.Controls.Add(this.btnSign, 1, 1);
            this.buttonPanel.Controls.Add(this.btnSave, 2, 1);
            this.buttonPanel.Controls.Add(this.btnDivide, 3, 1);
            this.buttonPanel.Controls.Add(this.btnDigit7, 0, 2);
            this.buttonPanel.Controls.Add(this.btnDigit8, 1, 2);
            this.buttonPanel.Controls.Add(this.btnDigit9, 2, 2);
            this.buttonPanel.Controls.Add(this.btnMultiply, 3, 2);
            this.buttonPanel.Controls.Add(this.btnDigit4, 0, 3);
            this.buttonPanel.Controls.Add(this.btnDigit5, 1, 3);
            this.buttonPanel.Controls.Add(this.btnDigit6, 2, 3);
            this.buttonPanel.Controls.Add(this.btnSubtract, 3, 3);
            this.buttonPanel.Controls.Add(this.btnDigit1, 0, 4);
            this.buttonPanel.Controls.Add(this.btnDigit2, 1, 4);
            this.buttonPanel.Controls.Add(this.btnDigit3, 2, 4);
            this.buttonPanel.Controls.Add(this.btnAdd, 3, 4);
            this.buttonPanel.Controls.Add(this.btnDigit0, 0, 5);
            this.buttonPanel.Controls.Add(this.btnDecimal, 1, 5);
            this.buttonPanel.Controls.Add(this.btnEquals, 2, 5);
            this.buttonPanel.SetColumnSpan(this.btnEquals, 2);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.RowCount = 6;
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.buttonPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.buttonPanel.TabIndex = 1;
            // 
            // buttons
            // 
            this.InitButton(this.btnPercent, "%");
            this.InitButton(this.btnCE, "CE");
            this.InitButton(this.btnClear, "C");
            this.InitButton(this.btnBack, "\u232B");
            this.InitButton(this.btnMod, "MOD");
            this.InitButton(this.btnSign, "\u00B1");
            this.InitButton(this.btnSave, "S");
            this.InitButton(this.btnDivide, "\u00F7");
            this.InitButton(this.btnDigit7, "7");
            this.InitButton(this.btnDigit8, "8");
            this.InitButton(this.btnDigit9, "9");
            this.InitButton(this.btnMultiply, "\u00D7");
            this.InitButton(this.btnDigit4, "4");
            this.InitButton(this.btnDigit5, "5");
            this.InitButton(this.btnDigit6, "6");
            this.InitButton(this.btnSubtract, "\u2212");
            this.InitButton(this.btnDigit1, "1");
            this.InitButton(this.btnDigit2, "2");
            this.InitButton(this.btnDigit3, "3");
            this.InitButton(this.btnAdd, "+");
            this.InitButton(this.btnDigit0, "0");
            this.InitButton(this.btnDecimal, ".");
            this.InitButton(this.btnEquals, "=");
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
            this.btnPercent.Click += new System.EventHandler(this.btnPercent_Click);
            this.btnMod.Click += new System.EventHandler(this.btnMod_Click);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnCE.Click += new System.EventHandler(this.btnCE_Click);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            this.btnSign.Click += new System.EventHandler(this.btnSign_Click);
            // 
            // memoryPanel
            // 
            this.memoryPanel.ColumnCount = 1;
            this.memoryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.memoryPanel.Controls.Add(this.memoryHeader, 0, 0);
            this.memoryPanel.Controls.Add(this.memoryFlow, 0, 1);
            this.memoryPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoryPanel.Name = "memoryPanel";
            this.memoryPanel.Padding = new System.Windows.Forms.Padding(0, 12, 12, 12);
            this.memoryPanel.RowCount = 2;
            this.memoryPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.memoryPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.memoryPanel.TabIndex = 1;
            // 
            // memoryHeader
            // 
            this.memoryHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoryHeader.Name = "memoryHeader";
            this.memoryHeader.Text = "Saved";
            this.memoryHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // memoryFlow
            // 
            this.memoryFlow.AutoScroll = true;
            this.memoryFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.memoryFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.memoryFlow.Name = "memoryFlow";
            this.memoryFlow.WrapContents = false;
            this.memoryFlow.TabIndex = 0;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 560);
            this.Controls.Add(this.outer);
            this.MinimumSize = new System.Drawing.Size(560, 460);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Calculator";
            this.outer.ResumeLayout(false);
            this.root.ResumeLayout(false);
            this.displayPanel.ResumeLayout(false);
            this.buttonPanel.ResumeLayout(false);
            this.memoryPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void InitButton(System.Windows.Forms.Button b, string text)
        {
            b.Text = text;
            b.Dock = System.Windows.Forms.DockStyle.Fill;
            b.Margin = new System.Windows.Forms.Padding(3);
            b.UseVisualStyleBackColor = true;
            b.TabStop = false;
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel outer;
        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.TableLayoutPanel displayPanel;
        private System.Windows.Forms.TableLayoutPanel buttonPanel;
        private System.Windows.Forms.Label lblDisplay;
        private System.Windows.Forms.Label lblHistory;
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
        private System.Windows.Forms.Button btnMod;
        private System.Windows.Forms.Button btnPercent;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCE;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnSign;
        private System.Windows.Forms.TableLayoutPanel memoryPanel;
        private System.Windows.Forms.Label memoryHeader;
        private System.Windows.Forms.FlowLayoutPanel memoryFlow;
    }
}
