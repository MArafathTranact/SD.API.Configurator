namespace SDAPIConfigurator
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
            label1 = new Label();
            label2 = new Label();
            txtEndPoint = new TextBox();
            txtToken = new TextBox();
            btnConnectAPI = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            groupBox1 = new GroupBox();
            lblSettingsTotal = new Label();
            lstSettings = new ListBox();
            txtSearchSettings = new TextBox();
            picloading = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picloading).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 7F, FontStyle.Bold);
            label1.Location = new Point(10, 50);
            label1.Name = "label1";
            label1.Size = new Size(101, 12);
            label1.TabIndex = 0;
            label1.Text = "SD API EndPoint";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 7F, FontStyle.Bold);
            label2.Location = new Point(10, 99);
            label2.Name = "label2";
            label2.Size = new Size(84, 12);
            label2.TabIndex = 1;
            label2.Text = "SD API Token";
            // 
            // txtEndPoint
            // 
            txtEndPoint.Location = new Point(115, 45);
            txtEndPoint.Name = "txtEndPoint";
            txtEndPoint.Size = new Size(116, 23);
            txtEndPoint.TabIndex = 2;
            // 
            // txtToken
            // 
            txtToken.Location = new Point(115, 94);
            txtToken.Name = "txtToken";
            txtToken.Size = new Size(116, 23);
            txtToken.TabIndex = 3;
            // 
            // btnConnectAPI
            // 
            btnConnectAPI.Font = new Font("Verdana", 9F, FontStyle.Bold);
            btnConnectAPI.Location = new Point(70, 244);
            btnConnectAPI.Name = "btnConnectAPI";
            btnConnectAPI.Size = new Size(75, 28);
            btnConnectAPI.TabIndex = 4;
            btnConnectAPI.Text = "Connect";
            btnConnectAPI.UseVisualStyleBackColor = true;
            btnConnectAPI.Click += btnConnectAPI_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Verdana", 9F, FontStyle.Bold);
            btnSave.Location = new Point(266, 244);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(67, 28);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Verdana", 9F, FontStyle.Bold);
            btnCancel.Location = new Point(349, 244);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(65, 28);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Close";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblSettingsTotal);
            groupBox1.Controls.Add(lstSettings);
            groupBox1.Font = new Font("Verdana", 9F);
            groupBox1.Location = new Point(239, 19);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(200, 211);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Settings";
            // 
            // lblSettingsTotal
            // 
            lblSettingsTotal.AutoSize = true;
            lblSettingsTotal.Location = new Point(126, 4);
            lblSettingsTotal.Name = "lblSettingsTotal";
            lblSettingsTotal.Size = new Size(46, 14);
            lblSettingsTotal.TabIndex = 1;
            lblSettingsTotal.Text = "Total :";
            lblSettingsTotal.Visible = false;
            // 
            // lstSettings
            // 
            lstSettings.FormattingEnabled = true;
            lstSettings.Location = new Point(6, 19);
            lstSettings.Name = "lstSettings";
            lstSettings.Size = new Size(188, 172);
            lstSettings.TabIndex = 0;
            // 
            // txtSearchSettings
            // 
            txtSearchSettings.Location = new Point(115, 142);
            txtSearchSettings.Name = "txtSearchSettings";
            txtSearchSettings.PlaceholderText = "Search Setting";
            txtSearchSettings.Size = new Size(114, 23);
            txtSearchSettings.TabIndex = 9;
            // 
            // picloading
            // 
            picloading.BackColor = Color.Transparent;
            picloading.Image = Properties.Resources.Loading;
            picloading.Location = new Point(161, 94);
            picloading.Name = "picloading";
            picloading.Size = new Size(100, 74);
            picloading.SizeMode = PictureBoxSizeMode.Zoom;
            picloading.TabIndex = 10;
            picloading.TabStop = false;
            picloading.Visible = false;
            picloading.WaitOnLoad = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(452, 287);
            Controls.Add(picloading);
            Controls.Add(txtSearchSettings);
            Controls.Add(groupBox1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnConnectAPI);
            Controls.Add(txtToken);
            Controls.Add(txtEndPoint);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "API Config";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picloading).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtEndPoint;
        private TextBox txtToken;
        private Button btnConnectAPI;
        private Button btnSave;
        private Button btnCancel;
        private GroupBox groupBox1;
        private ListBox lstSettings;
        private Label lblSettingsTotal;
        private TextBox txtSearchSettings;
        private PictureBox picloading;
    }
}
