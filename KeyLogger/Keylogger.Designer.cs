namespace KeyLogger
{
    partial class Keylogger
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
            startButton = new System.Windows.Forms.Button();
            stopButton = new System.Windows.Forms.Button();
            stateLabel = new System.Windows.Forms.Label();
            selectFileButton = new System.Windows.Forms.Button();
            logFileLabel = new System.Windows.Forms.Label();
            tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // startButton
            // 
            startButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            startButton.BackColor = System.Drawing.SystemColors.Highlight;
            startButton.Enabled = false;
            startButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            startButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            startButton.Location = new System.Drawing.Point(78, 12);
            startButton.Name = "startButton";
            startButton.Size = new System.Drawing.Size(256, 60);
            startButton.TabIndex = 1;
            startButton.Text = "Start Logging";
            startButton.UseVisualStyleBackColor = false;
            startButton.Click += StartBtnClick;
            // 
            // stopButton
            // 
            stopButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            stopButton.BackColor = System.Drawing.SystemColors.Highlight;
            stopButton.Enabled = false;
            stopButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            stopButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            stopButton.Location = new System.Drawing.Point(78, 96);
            stopButton.Name = "stopButton";
            stopButton.Size = new System.Drawing.Size(256, 60);
            stopButton.TabIndex = 2;
            stopButton.Text = "Stop Logging";
            stopButton.UseVisualStyleBackColor = false;
            stopButton.Click += StopBtnClick;
            // 
            // stateLabel
            // 
            stateLabel.AutoSize = true;
            stateLabel.Font = new System.Drawing.Font("Lucida Sans", 11F);
            stateLabel.Location = new System.Drawing.Point(3, 0);
            stateLabel.Name = "stateLabel";
            stateLabel.Size = new System.Drawing.Size(68, 22);
            stateLabel.TabIndex = 4;
            stateLabel.Text = "State: ";
            // 
            // selectFileButton
            // 
            selectFileButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            selectFileButton.BackColor = System.Drawing.SystemColors.Highlight;
            selectFileButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            selectFileButton.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            selectFileButton.Location = new System.Drawing.Point(78, 180);
            selectFileButton.Name = "selectFileButton";
            selectFileButton.Size = new System.Drawing.Size(256, 60);
            selectFileButton.TabIndex = 5;
            selectFileButton.Text = "Select Log File";
            selectFileButton.UseVisualStyleBackColor = false;
            selectFileButton.Click += SelectBtnClick;
            // 
            // logFileLabel
            // 
            logFileLabel.AutoSize = true;
            logFileLabel.Font = new System.Drawing.Font("Lucida Sans", 11F);
            logFileLabel.Location = new System.Drawing.Point(3, 45);
            logFileLabel.Name = "logFileLabel";
            logFileLabel.Size = new System.Drawing.Size(144, 22);
            logFileLabel.TabIndex = 6;
            logFileLabel.Text = "Log File: None";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(startButton, 0, 0);
            tableLayoutPanel1.Controls.Add(stopButton, 0, 1);
            tableLayoutPanel1.Controls.Add(selectFileButton, 0, 2);
            tableLayoutPanel1.Location = new System.Drawing.Point(182, 93);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new System.Drawing.Size(412, 253);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel1, 0, 2);
            tableLayoutPanel2.Controls.Add(stateLabel, 0, 0);
            tableLayoutPanel2.Controls.Add(logFileLabel, 0, 1);
            tableLayoutPanel2.Location = new System.Drawing.Point(12, 12);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            tableLayoutPanel2.Size = new System.Drawing.Size(776, 426);
            tableLayoutPanel2.TabIndex = 8;
            // 
            // Keylogger
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(tableLayoutPanel2);
            Name = "Keylogger";
            Text = "Keylogger";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button startButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Label stateLabel;
        private System.Windows.Forms.Button selectFileButton;
        private System.Windows.Forms.Label logFileLabel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}