namespace WinFormsApp1
{
    partial class Form1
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            btnStop = new Button();
            btnStart = new Button();
            richTextBoxLog = new RichTextBox();
            dgRequests = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Time = new DataGridViewTextBoxColumn();
            Method = new DataGridViewTextBoxColumn();
            URL = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            Size = new DataGridViewTextBoxColumn();
            Host = new DataGridViewTextBoxColumn();
            ContentType = new DataGridViewTextBoxColumn();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            lbInfoProxy = new Label();
            textBoxInfo = new TextBox();
            btnClear = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            webViewShow = new Microsoft.Web.WebView2.WinForms.WebView2();
            ((System.ComponentModel.ISupportInitialize)dgRequests).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webViewShow).BeginInit();
            SuspendLayout();
            // 
            // btnStop
            // 
            btnStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnStop.Location = new Point(1109, 17);
            btnStop.Margin = new Padding(3, 4, 3, 4);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(86, 31);
            btnStop.TabIndex = 0;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnStart
            // 
            btnStart.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnStart.Location = new Point(1017, 17);
            btnStart.Margin = new Padding(3, 4, 3, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(86, 31);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // richTextBoxLog
            // 
            richTextBoxLog.Dock = DockStyle.Fill;
            richTextBoxLog.Location = new Point(3, 4);
            richTextBoxLog.Margin = new Padding(3, 4, 3, 4);
            richTextBoxLog.Name = "richTextBoxLog";
            richTextBoxLog.Size = new Size(1191, 129);
            richTextBoxLog.TabIndex = 3;
            richTextBoxLog.Text = "";
            // 
            // dgRequests
            // 
            dgRequests.AllowUserToAddRows = false;
            dgRequests.BackgroundColor = SystemColors.ControlLightLight;
            dgRequests.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.MenuHighlight;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgRequests.Columns.AddRange(new DataGridViewColumn[] { ID, Time, Method, URL, Status, Size, Host, ContentType });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.MenuHighlight;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgRequests.DefaultCellStyle = dataGridViewCellStyle2;
            dgRequests.Dock = DockStyle.Fill;
            dgRequests.EnableHeadersVisualStyles = false;
            dgRequests.Location = new Point(3, 4);
            dgRequests.Margin = new Padding(3, 4, 3, 4);
            dgRequests.Name = "dgRequests";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.MenuHighlight;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgRequests.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgRequests.RowHeadersWidth = 51;
            dgRequests.Size = new Size(1205, 363);
            dgRequests.TabIndex = 5;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.Width = 125;
            // 
            // Time
            // 
            Time.HeaderText = "Time";
            Time.MinimumWidth = 6;
            Time.Name = "Time";
            Time.Width = 125;
            // 
            // Method
            // 
            Method.HeaderText = "Method";
            Method.MinimumWidth = 6;
            Method.Name = "Method";
            Method.Width = 125;
            // 
            // URL
            // 
            URL.HeaderText = "URL";
            URL.MinimumWidth = 300;
            URL.Name = "URL";
            URL.Width = 300;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 125;
            // 
            // Size
            // 
            Size.HeaderText = "Size";
            Size.MinimumWidth = 6;
            Size.Name = "Size";
            Size.Width = 125;
            // 
            // Host
            // 
            Host.HeaderText = "Host";
            Host.MinimumWidth = 6;
            Host.Name = "Host";
            Host.Width = 125;
            // 
            // ContentType
            // 
            ContentType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ContentType.HeaderText = "ContentType";
            ContentType.MinimumWidth = 6;
            ContentType.Name = "ContentType";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(dgRequests, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 2);
            tableLayoutPanel1.Controls.Add(tabControl1, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 67.5675659F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 32.43243F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tableLayoutPanel1.Size = new Size(1211, 630);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // panel1
            // 
            panel1.Controls.Add(lbInfoProxy);
            panel1.Controls.Add(textBoxInfo);
            panel1.Controls.Add(btnClear);
            panel1.Controls.Add(btnStart);
            panel1.Controls.Add(btnStop);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 553);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1205, 73);
            panel1.TabIndex = 6;
            // 
            // lbInfoProxy
            // 
            lbInfoProxy.AutoSize = true;
            lbInfoProxy.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbInfoProxy.ForeColor = Color.FromArgb(64, 64, 64);
            lbInfoProxy.Location = new Point(9, 17);
            lbInfoProxy.Name = "lbInfoProxy";
            lbInfoProxy.Size = new Size(96, 20);
            lbInfoProxy.TabIndex = 9;
            lbInfoProxy.Text = "Info Proxy:...";
            // 
            // textBoxInfo
            // 
            textBoxInfo.BorderStyle = BorderStyle.None;
            textBoxInfo.ForeColor = Color.FromArgb(255, 128, 0);
            textBoxInfo.Location = new Point(494, 17);
            textBoxInfo.Margin = new Padding(3, 4, 3, 4);
            textBoxInfo.Name = "textBoxInfo";
            textBoxInfo.Size = new Size(424, 20);
            textBoxInfo.TabIndex = 8;
            textBoxInfo.Visible = false;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClear.Location = new Point(924, 17);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(86, 31);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(3, 375);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1205, 170);
            tabControl1.TabIndex = 7;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(richTextBoxLog);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(3, 4, 3, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 4, 3, 4);
            tabPage1.Size = new Size(1197, 137);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Log Contain";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(webViewShow);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(3, 4, 3, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3, 4, 3, 4);
            tabPage2.Size = new Size(1197, 137);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "ViewWithFaker";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // webViewShow
            // 
            webViewShow.AllowExternalDrop = true;
            webViewShow.CreationProperties = null;
            webViewShow.DefaultBackgroundColor = Color.White;
            webViewShow.Dock = DockStyle.Fill;
            webViewShow.Location = new Point(3, 4);
            webViewShow.Margin = new Padding(3, 4, 3, 4);
            webViewShow.Name = "webViewShow";
            webViewShow.Size = new Size(1191, 129);
            webViewShow.TabIndex = 0;
            webViewShow.ZoomFactor = 1D;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1211, 630);
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Network monitoring And Attacker by Toan704 | 1.0.0.0";
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dgRequests).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)webViewShow).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnStop;
        private Button btnStart;
        private RichTextBox richTextBoxLog;
        private DataGridView dgRequests;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewShow;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Time;
        private DataGridViewTextBoxColumn Method;
        private DataGridViewTextBoxColumn URL;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn Size;
        private DataGridViewTextBoxColumn Host;
        private DataGridViewTextBoxColumn ContentType;
        private Button btnClear;
        private TextBox textBoxInfo;
        private Label lbInfoProxy;
    }
}
