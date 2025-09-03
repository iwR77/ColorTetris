namespace ColorTetris.Forms
{
    partial class GameSettingsForm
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
            SettingsLabel = new Label();
            SettingsPanel = new Panel();
            ResetSettingsButton = new Button();
            CancelButton = new Button();
            SaveButton = new Button();
            RowsCountValueLabel = new Label();
            RowsCountTrackBar = new TrackBar();
            RowsCountLabel = new Label();
            ColumnsCountValueLabel = new Label();
            ColumnsCountTrackBar = new TrackBar();
            ColumnsCountLabel = new Label();
            FallSpeedInMsValueLabel = new Label();
            FallSpeedInMsTrackBar = new TrackBar();
            FallSpeedInMsLabel = new Label();
            SettingsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)RowsCountTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ColumnsCountTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FallSpeedInMsTrackBar).BeginInit();
            SuspendLayout();
            // 
            // SettingsLabel
            // 
            SettingsLabel.Anchor = AnchorStyles.None;
            SettingsLabel.AutoSize = true;
            SettingsLabel.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);
            SettingsLabel.Location = new Point(179, 9);
            SettingsLabel.Name = "SettingsLabel";
            SettingsLabel.Size = new Size(117, 37);
            SettingsLabel.TabIndex = 2;
            SettingsLabel.Text = "Settings";
            // 
            // SettingsPanel
            // 
            SettingsPanel.Controls.Add(ResetSettingsButton);
            SettingsPanel.Controls.Add(CancelButton);
            SettingsPanel.Controls.Add(SaveButton);
            SettingsPanel.Controls.Add(RowsCountValueLabel);
            SettingsPanel.Controls.Add(RowsCountTrackBar);
            SettingsPanel.Controls.Add(RowsCountLabel);
            SettingsPanel.Controls.Add(ColumnsCountValueLabel);
            SettingsPanel.Controls.Add(ColumnsCountTrackBar);
            SettingsPanel.Controls.Add(ColumnsCountLabel);
            SettingsPanel.Controls.Add(FallSpeedInMsValueLabel);
            SettingsPanel.Controls.Add(FallSpeedInMsTrackBar);
            SettingsPanel.Controls.Add(FallSpeedInMsLabel);
            SettingsPanel.Dock = DockStyle.Bottom;
            SettingsPanel.Location = new Point(0, 62);
            SettingsPanel.Margin = new Padding(0);
            SettingsPanel.Name = "SettingsPanel";
            SettingsPanel.Size = new Size(467, 282);
            SettingsPanel.TabIndex = 3;
            // 
            // ResetSettingsButton
            // 
            ResetSettingsButton.Anchor = AnchorStyles.None;
            ResetSettingsButton.BackColor = Color.Transparent;
            ResetSettingsButton.Cursor = Cursors.Hand;
            ResetSettingsButton.FlatAppearance.BorderColor = Color.Gainsboro;
            ResetSettingsButton.FlatAppearance.BorderSize = 2;
            ResetSettingsButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ResetSettingsButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            ResetSettingsButton.FlatStyle = FlatStyle.Flat;
            ResetSettingsButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ResetSettingsButton.ForeColor = Color.DimGray;
            ResetSettingsButton.Location = new Point(313, 207);
            ResetSettingsButton.Name = "ResetSettingsButton";
            ResetSettingsButton.Size = new Size(125, 49);
            ResetSettingsButton.TabIndex = 19;
            ResetSettingsButton.Text = "Reset";
            ResetSettingsButton.UseVisualStyleBackColor = false;
            ResetSettingsButton.Click += ResetSettingsButton_Click;
            // 
            // CancelButton
            // 
            CancelButton.Anchor = AnchorStyles.None;
            CancelButton.BackColor = Color.Transparent;
            CancelButton.Cursor = Cursors.Hand;
            CancelButton.DialogResult = DialogResult.Cancel;
            CancelButton.FlatAppearance.BorderColor = Color.Gainsboro;
            CancelButton.FlatAppearance.BorderSize = 2;
            CancelButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            CancelButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            CancelButton.FlatStyle = FlatStyle.Flat;
            CancelButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            CancelButton.ForeColor = Color.DimGray;
            CancelButton.Location = new Point(171, 207);
            CancelButton.Name = "CancelButton";
            CancelButton.Size = new Size(125, 49);
            CancelButton.TabIndex = 18;
            CancelButton.Text = "Cancel";
            CancelButton.UseVisualStyleBackColor = false;
            // 
            // SaveButton
            // 
            SaveButton.Anchor = AnchorStyles.None;
            SaveButton.BackColor = Color.Transparent;
            SaveButton.Cursor = Cursors.Hand;
            SaveButton.DialogResult = DialogResult.OK;
            SaveButton.FlatAppearance.BorderColor = Color.Gainsboro;
            SaveButton.FlatAppearance.BorderSize = 2;
            SaveButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            SaveButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            SaveButton.FlatStyle = FlatStyle.Flat;
            SaveButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SaveButton.ForeColor = Color.DimGray;
            SaveButton.Location = new Point(28, 207);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(125, 49);
            SaveButton.TabIndex = 17;
            SaveButton.Text = "Save";
            SaveButton.UseVisualStyleBackColor = false;
            SaveButton.Click += SaveButton_Click;
            // 
            // RowsCountValueLabel
            // 
            RowsCountValueLabel.Anchor = AnchorStyles.None;
            RowsCountValueLabel.AutoSize = true;
            RowsCountValueLabel.FlatStyle = FlatStyle.Flat;
            RowsCountValueLabel.Font = new Font("Segoe UI", 13F);
            RowsCountValueLabel.Location = new Point(384, 140);
            RowsCountValueLabel.Name = "RowsCountValueLabel";
            RowsCountValueLabel.Size = new Size(25, 30);
            RowsCountValueLabel.TabIndex = 16;
            RowsCountValueLabel.Text = "0";
            // 
            // RowsCountTrackBar
            // 
            RowsCountTrackBar.Anchor = AnchorStyles.None;
            RowsCountTrackBar.AutoSize = false;
            RowsCountTrackBar.Location = new Point(182, 140);
            RowsCountTrackBar.Maximum = 24;
            RowsCountTrackBar.Minimum = 7;
            RowsCountTrackBar.Name = "RowsCountTrackBar";
            RowsCountTrackBar.Size = new Size(196, 32);
            RowsCountTrackBar.TabIndex = 15;
            RowsCountTrackBar.TickStyle = TickStyle.None;
            RowsCountTrackBar.Value = 7;
            RowsCountTrackBar.Scroll += RowsCountTrackBar_Scroll;
            // 
            // RowsCountLabel
            // 
            RowsCountLabel.Anchor = AnchorStyles.None;
            RowsCountLabel.AutoSize = true;
            RowsCountLabel.Font = new Font("Segoe UI", 13F);
            RowsCountLabel.Location = new Point(28, 131);
            RowsCountLabel.Name = "RowsCountLabel";
            RowsCountLabel.Size = new Size(63, 30);
            RowsCountLabel.TabIndex = 14;
            RowsCountLabel.Text = "Rows";
            // 
            // ColumnsCountValueLabel
            // 
            ColumnsCountValueLabel.Anchor = AnchorStyles.None;
            ColumnsCountValueLabel.AutoSize = true;
            ColumnsCountValueLabel.FlatStyle = FlatStyle.Flat;
            ColumnsCountValueLabel.Font = new Font("Segoe UI", 13F);
            ColumnsCountValueLabel.Location = new Point(384, 75);
            ColumnsCountValueLabel.Name = "ColumnsCountValueLabel";
            ColumnsCountValueLabel.Size = new Size(25, 30);
            ColumnsCountValueLabel.TabIndex = 13;
            ColumnsCountValueLabel.Text = "0";
            // 
            // ColumnsCountTrackBar
            // 
            ColumnsCountTrackBar.Anchor = AnchorStyles.None;
            ColumnsCountTrackBar.AutoSize = false;
            ColumnsCountTrackBar.Location = new Point(181, 77);
            ColumnsCountTrackBar.Maximum = 35;
            ColumnsCountTrackBar.Minimum = 10;
            ColumnsCountTrackBar.Name = "ColumnsCountTrackBar";
            ColumnsCountTrackBar.Size = new Size(196, 32);
            ColumnsCountTrackBar.TabIndex = 12;
            ColumnsCountTrackBar.TickStyle = TickStyle.None;
            ColumnsCountTrackBar.Value = 10;
            ColumnsCountTrackBar.Scroll += ColumnsCountTrackBar_Scroll;
            // 
            // ColumnsCountLabel
            // 
            ColumnsCountLabel.Anchor = AnchorStyles.None;
            ColumnsCountLabel.AutoSize = true;
            ColumnsCountLabel.Font = new Font("Segoe UI", 13F);
            ColumnsCountLabel.Location = new Point(27, 77);
            ColumnsCountLabel.Name = "ColumnsCountLabel";
            ColumnsCountLabel.Size = new Size(97, 30);
            ColumnsCountLabel.TabIndex = 11;
            ColumnsCountLabel.Text = "Columns";
            // 
            // FallSpeedInMsValueLabel
            // 
            FallSpeedInMsValueLabel.Anchor = AnchorStyles.None;
            FallSpeedInMsValueLabel.AutoSize = true;
            FallSpeedInMsValueLabel.FlatStyle = FlatStyle.Flat;
            FallSpeedInMsValueLabel.Font = new Font("Segoe UI", 13F);
            FallSpeedInMsValueLabel.Location = new Point(383, 19);
            FallSpeedInMsValueLabel.Name = "FallSpeedInMsValueLabel";
            FallSpeedInMsValueLabel.Size = new Size(61, 30);
            FallSpeedInMsValueLabel.TabIndex = 10;
            FallSpeedInMsValueLabel.Text = "0000";
            // 
            // FallSpeedInMsTrackBar
            // 
            FallSpeedInMsTrackBar.Anchor = AnchorStyles.None;
            FallSpeedInMsTrackBar.AutoSize = false;
            FallSpeedInMsTrackBar.LargeChange = 100;
            FallSpeedInMsTrackBar.Location = new Point(181, 19);
            FallSpeedInMsTrackBar.Maximum = 2000;
            FallSpeedInMsTrackBar.Minimum = 100;
            FallSpeedInMsTrackBar.Name = "FallSpeedInMsTrackBar";
            FallSpeedInMsTrackBar.Size = new Size(196, 32);
            FallSpeedInMsTrackBar.SmallChange = 100;
            FallSpeedInMsTrackBar.TabIndex = 9;
            FallSpeedInMsTrackBar.TickFrequency = 15;
            FallSpeedInMsTrackBar.TickStyle = TickStyle.None;
            FallSpeedInMsTrackBar.Value = 100;
            FallSpeedInMsTrackBar.Scroll += FallSpeedInMsTrackBar_Scroll;
            // 
            // FallSpeedInMsLabel
            // 
            FallSpeedInMsLabel.Anchor = AnchorStyles.None;
            FallSpeedInMsLabel.AutoSize = true;
            FallSpeedInMsLabel.Font = new Font("Segoe UI", 13F);
            FallSpeedInMsLabel.Location = new Point(27, 19);
            FallSpeedInMsLabel.Name = "FallSpeedInMsLabel";
            FallSpeedInMsLabel.Size = new Size(151, 30);
            FallSpeedInMsLabel.TabIndex = 8;
            FallSpeedInMsLabel.Text = "Fall speed(ms)";
            // 
            // GameSettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(467, 344);
            Controls.Add(SettingsPanel);
            Controls.Add(SettingsLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "GameSettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Load += GameSettingsForm_Load;
            KeyUp += GameSettingsForm_KeyUp;
            SettingsPanel.ResumeLayout(false);
            SettingsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)RowsCountTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)ColumnsCountTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)FallSpeedInMsTrackBar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SettingsLabel;
        private Panel SettingsPanel;
        private Label FallSpeedInMsLabel;
        private Label FallSpeedInMsValueLabel;
        private TrackBar FallSpeedInMsTrackBar;
        private Label RowsCountValueLabel;
        private TrackBar RowsCountTrackBar;
        private Label RowsCountLabel;
        private Label ColumnsCountValueLabel;
        private TrackBar ColumnsCountTrackBar;
        private Label ColumnsCountLabel;
        private new Button CancelButton;
        private Button SaveButton;
        private Button ResetSettingsButton;
    }
}