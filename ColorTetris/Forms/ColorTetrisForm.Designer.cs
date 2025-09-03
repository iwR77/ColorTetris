namespace ColorTetris
{
    partial class ColorTetrisForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ColorTetrisForm));
            GameTimer = new System.Windows.Forms.Timer(components);
            AppTableLayoutPanel = new TableLayoutPanel();
            ControlsPanel = new Panel();
            ControlsTableLayoutPanel = new TableLayoutPanel();
            OpenHelpFormButton = new Button();
            OpenSettingsFormButton = new Button();
            HighScorePanel = new Panel();
            HighScoreValueLabel = new Label();
            HighScoreLabel = new Label();
            PlayerPerfomancePanel = new Panel();
            LinesClearedValueLabel = new Label();
            LinesClearedLabel = new Label();
            ScoreValueLabel = new Label();
            ScoreLabel = new Label();
            ToggleGameButton = new Button();
            GridPanel = new Panel();
            AppTableLayoutPanel.SuspendLayout();
            ControlsPanel.SuspendLayout();
            ControlsTableLayoutPanel.SuspendLayout();
            HighScorePanel.SuspendLayout();
            PlayerPerfomancePanel.SuspendLayout();
            SuspendLayout();
            // 
            // GameTimer
            // 
            GameTimer.Interval = 1000;
            GameTimer.Tick += GameTimer_Tick;
            // 
            // AppTableLayoutPanel
            // 
            AppTableLayoutPanel.AutoSize = true;
            AppTableLayoutPanel.ColumnCount = 2;
            AppTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            AppTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            AppTableLayoutPanel.Controls.Add(ControlsPanel, 1, 0);
            AppTableLayoutPanel.Controls.Add(GridPanel, 0, 0);
            AppTableLayoutPanel.Dock = DockStyle.Fill;
            AppTableLayoutPanel.Location = new Point(0, 0);
            AppTableLayoutPanel.Margin = new Padding(0);
            AppTableLayoutPanel.Name = "AppTableLayoutPanel";
            AppTableLayoutPanel.RowCount = 1;
            AppTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            AppTableLayoutPanel.Size = new Size(682, 653);
            AppTableLayoutPanel.TabIndex = 3;
            // 
            // ControlsPanel
            // 
            ControlsPanel.Controls.Add(ControlsTableLayoutPanel);
            ControlsPanel.Controls.Add(HighScorePanel);
            ControlsPanel.Controls.Add(PlayerPerfomancePanel);
            ControlsPanel.Controls.Add(ToggleGameButton);
            ControlsPanel.Dock = DockStyle.Fill;
            ControlsPanel.Location = new Point(382, 0);
            ControlsPanel.Margin = new Padding(0);
            ControlsPanel.Name = "ControlsPanel";
            ControlsPanel.Size = new Size(300, 653);
            ControlsPanel.TabIndex = 1;
            // 
            // ControlsTableLayoutPanel
            // 
            ControlsTableLayoutPanel.ColumnCount = 2;
            ControlsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ControlsTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            ControlsTableLayoutPanel.Controls.Add(OpenHelpFormButton, 0, 0);
            ControlsTableLayoutPanel.Controls.Add(OpenSettingsFormButton, 1, 0);
            ControlsTableLayoutPanel.Location = new Point(170, 40);
            ControlsTableLayoutPanel.Name = "ControlsTableLayoutPanel";
            ControlsTableLayoutPanel.RowCount = 1;
            ControlsTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ControlsTableLayoutPanel.Size = new Size(85, 45);
            ControlsTableLayoutPanel.TabIndex = 7;
            // 
            // OpenHelpFormButton
            // 
            OpenHelpFormButton.BackColor = Color.Transparent;
            OpenHelpFormButton.Cursor = Cursors.Hand;
            OpenHelpFormButton.Dock = DockStyle.Fill;
            OpenHelpFormButton.FlatAppearance.BorderColor = Color.Gainsboro;
            OpenHelpFormButton.FlatAppearance.BorderSize = 0;
            OpenHelpFormButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            OpenHelpFormButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            OpenHelpFormButton.FlatStyle = FlatStyle.Flat;
            OpenHelpFormButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            OpenHelpFormButton.ForeColor = Color.DimGray;
            OpenHelpFormButton.Location = new Point(3, 3);
            OpenHelpFormButton.Name = "OpenHelpFormButton";
            OpenHelpFormButton.Size = new Size(36, 39);
            OpenHelpFormButton.TabIndex = 3;
            OpenHelpFormButton.Text = "?";
            OpenHelpFormButton.UseVisualStyleBackColor = false;
            OpenHelpFormButton.Click += OpenHelpFormButton_Click;
            // 
            // OpenSettingsFormButton
            // 
            OpenSettingsFormButton.BackColor = Color.Transparent;
            OpenSettingsFormButton.Cursor = Cursors.Hand;
            OpenSettingsFormButton.Dock = DockStyle.Fill;
            OpenSettingsFormButton.FlatAppearance.BorderColor = Color.Gainsboro;
            OpenSettingsFormButton.FlatAppearance.BorderSize = 0;
            OpenSettingsFormButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            OpenSettingsFormButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            OpenSettingsFormButton.FlatStyle = FlatStyle.Flat;
            OpenSettingsFormButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            OpenSettingsFormButton.ForeColor = Color.DimGray;
            OpenSettingsFormButton.Location = new Point(45, 3);
            OpenSettingsFormButton.Name = "OpenSettingsFormButton";
            OpenSettingsFormButton.Size = new Size(37, 39);
            OpenSettingsFormButton.TabIndex = 4;
            OpenSettingsFormButton.Text = "⚙️";
            OpenSettingsFormButton.UseVisualStyleBackColor = false;
            OpenSettingsFormButton.Click += OpenSettingsFormButton_Click;
            // 
            // HighScorePanel
            // 
            HighScorePanel.Anchor = AnchorStyles.None;
            HighScorePanel.Controls.Add(HighScoreValueLabel);
            HighScorePanel.Controls.Add(HighScoreLabel);
            HighScorePanel.Location = new Point(46, 114);
            HighScorePanel.Name = "HighScorePanel";
            HighScorePanel.Size = new Size(209, 82);
            HighScorePanel.TabIndex = 6;
            HighScorePanel.Paint += HighScorePanel_Paint;
            // 
            // HighScoreValueLabel
            // 
            HighScoreValueLabel.BackColor = Color.Transparent;
            HighScoreValueLabel.Dock = DockStyle.Bottom;
            HighScoreValueLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            HighScoreValueLabel.Location = new Point(0, 36);
            HighScoreValueLabel.Name = "HighScoreValueLabel";
            HighScoreValueLabel.Size = new Size(209, 46);
            HighScoreValueLabel.TabIndex = 4;
            HighScoreValueLabel.Text = "0";
            HighScoreValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HighScoreLabel
            // 
            HighScoreLabel.BackColor = Color.Transparent;
            HighScoreLabel.Dock = DockStyle.Top;
            HighScoreLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            HighScoreLabel.Location = new Point(0, 0);
            HighScoreLabel.Name = "HighScoreLabel";
            HighScoreLabel.Size = new Size(209, 42);
            HighScoreLabel.TabIndex = 2;
            HighScoreLabel.Text = "High score";
            HighScoreLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PlayerPerfomancePanel
            // 
            PlayerPerfomancePanel.Anchor = AnchorStyles.None;
            PlayerPerfomancePanel.BackColor = Color.White;
            PlayerPerfomancePanel.Controls.Add(LinesClearedValueLabel);
            PlayerPerfomancePanel.Controls.Add(LinesClearedLabel);
            PlayerPerfomancePanel.Controls.Add(ScoreValueLabel);
            PlayerPerfomancePanel.Controls.Add(ScoreLabel);
            PlayerPerfomancePanel.Location = new Point(46, 224);
            PlayerPerfomancePanel.Name = "PlayerPerfomancePanel";
            PlayerPerfomancePanel.Size = new Size(209, 143);
            PlayerPerfomancePanel.TabIndex = 5;
            PlayerPerfomancePanel.Paint += PlayerPerfomancePanel_Paint;
            // 
            // LinesClearedValueLabel
            // 
            LinesClearedValueLabel.Anchor = AnchorStyles.None;
            LinesClearedValueLabel.BackColor = Color.Transparent;
            LinesClearedValueLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LinesClearedValueLabel.Location = new Point(5, 108);
            LinesClearedValueLabel.Name = "LinesClearedValueLabel";
            LinesClearedValueLabel.Size = new Size(199, 31);
            LinesClearedValueLabel.TabIndex = 3;
            LinesClearedValueLabel.Text = "0";
            LinesClearedValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LinesClearedLabel
            // 
            LinesClearedLabel.Anchor = AnchorStyles.None;
            LinesClearedLabel.AutoSize = true;
            LinesClearedLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            LinesClearedLabel.Location = new Point(70, 77);
            LinesClearedLabel.Name = "LinesClearedLabel";
            LinesClearedLabel.Size = new Size(66, 31);
            LinesClearedLabel.TabIndex = 2;
            LinesClearedLabel.Text = "Lines";
            // 
            // ScoreValueLabel
            // 
            ScoreValueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            ScoreValueLabel.BackColor = Color.Transparent;
            ScoreValueLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ScoreValueLabel.Location = new Point(3, 38);
            ScoreValueLabel.Name = "ScoreValueLabel";
            ScoreValueLabel.Size = new Size(203, 39);
            ScoreValueLabel.TabIndex = 1;
            ScoreValueLabel.Text = "0";
            ScoreValueLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ScoreLabel
            // 
            ScoreLabel.Anchor = AnchorStyles.None;
            ScoreLabel.AutoSize = true;
            ScoreLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ScoreLabel.Location = new Point(70, 7);
            ScoreLabel.Name = "ScoreLabel";
            ScoreLabel.Size = new Size(70, 31);
            ScoreLabel.TabIndex = 0;
            ScoreLabel.Text = "Score";
            // 
            // ToggleGameButton
            // 
            ToggleGameButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ToggleGameButton.BackColor = Color.Transparent;
            ToggleGameButton.Cursor = Cursors.Hand;
            ToggleGameButton.FlatAppearance.BorderColor = Color.Gainsboro;
            ToggleGameButton.FlatAppearance.BorderSize = 2;
            ToggleGameButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ToggleGameButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            ToggleGameButton.FlatStyle = FlatStyle.Flat;
            ToggleGameButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ToggleGameButton.ForeColor = Color.DimGray;
            ToggleGameButton.Location = new Point(46, 544);
            ToggleGameButton.Name = "ToggleGameButton";
            ToggleGameButton.Size = new Size(209, 69);
            ToggleGameButton.TabIndex = 1;
            ToggleGameButton.Text = "Run";
            ToggleGameButton.UseVisualStyleBackColor = false;
            ToggleGameButton.Click += ToggleGameButton_Click;
            // 
            // GridPanel
            // 
            GridPanel.Anchor = AnchorStyles.Right;
            GridPanel.Location = new Point(40, 40);
            GridPanel.Margin = new Padding(40, 40, 0, 40);
            GridPanel.Name = "GridPanel";
            GridPanel.Size = new Size(342, 573);
            GridPanel.TabIndex = 0;
            GridPanel.Paint += GameGridPanel_Paint;
            // 
            // ColorTetrisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.White;
            ClientSize = new Size(682, 653);
            Controls.Add(AppTableLayoutPanel);
            DoubleBuffered = true;
            ForeColor = Color.DimGray;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MaximizeBox = false;
            MinimumSize = new Size(700, 700);
            Name = "ColorTetrisForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tetris";
            Load += ColorTetrisForm_Load;
            KeyDown += ColorTetrisForm_KeyDown;
            Resize += ColorTetrisForm_Resize;
            AppTableLayoutPanel.ResumeLayout(false);
            ControlsPanel.ResumeLayout(false);
            ControlsTableLayoutPanel.ResumeLayout(false);
            HighScorePanel.ResumeLayout(false);
            PlayerPerfomancePanel.ResumeLayout(false);
            PlayerPerfomancePanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Timer GameTimer;
        private TableLayoutPanel AppTableLayoutPanel;
        private Panel ControlsPanel;
        private Label ScoreLabel;
        private Label HighScoreLabel;
        private Button ToggleGameButton;
        private Panel GridPanel;
        private Button OpenHelpFormButton;
        private Button OpenSettingsFormButton;
        private Panel PlayerPerfomancePanel;
        private Panel HighScorePanel;
        private Label ScoreValueLabel;
        private Label LinesClearedValueLabel;
        private Label LinesClearedLabel;
        private TableLayoutPanel ControlsTableLayoutPanel;
        private Label HighScoreValueLabel;
    }
}
