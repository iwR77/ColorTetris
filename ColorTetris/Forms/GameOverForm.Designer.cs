namespace ColorTetris
{
    partial class GameOverForm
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
            GameOverLabel = new Label();
            RestartButton = new Button();
            ScoreLabel = new Label();
            ExitButton = new Button();
            ClearedLinesLabel = new Label();
            SuspendLayout();
            // 
            // GameOverLabel
            // 
            GameOverLabel.AutoSize = true;
            GameOverLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            GameOverLabel.Location = new Point(105, 49);
            GameOverLabel.Name = "GameOverLabel";
            GameOverLabel.Size = new Size(188, 41);
            GameOverLabel.TabIndex = 1;
            GameOverLabel.Text = "GAME OVER";
            // 
            // RestartButton
            // 
            RestartButton.BackColor = Color.Transparent;
            RestartButton.Cursor = Cursors.Hand;
            RestartButton.DialogResult = DialogResult.Retry;
            RestartButton.FlatAppearance.BorderColor = Color.Gainsboro;
            RestartButton.FlatAppearance.BorderSize = 2;
            RestartButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            RestartButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            RestartButton.FlatStyle = FlatStyle.Flat;
            RestartButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            RestartButton.ForeColor = Color.DimGray;
            RestartButton.Location = new Point(72, 262);
            RestartButton.Name = "RestartButton";
            RestartButton.Size = new Size(116, 52);
            RestartButton.TabIndex = 2;
            RestartButton.Text = "Restart";
            RestartButton.UseVisualStyleBackColor = false;
            // 
            // ScoreLabel
            // 
            ScoreLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ScoreLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ScoreLabel.Location = new Point(42, 124);
            ScoreLabel.Name = "ScoreLabel";
            ScoreLabel.Size = new Size(312, 31);
            ScoreLabel.TabIndex = 3;
            ScoreLabel.Text = "Score: 0";
            ScoreLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ExitButton
            // 
            ExitButton.BackColor = Color.Transparent;
            ExitButton.Cursor = Cursors.Hand;
            ExitButton.DialogResult = DialogResult.Cancel;
            ExitButton.FlatAppearance.BorderColor = Color.Gainsboro;
            ExitButton.FlatAppearance.BorderSize = 2;
            ExitButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ExitButton.FlatAppearance.MouseOverBackColor = Color.LightGray;
            ExitButton.FlatStyle = FlatStyle.Flat;
            ExitButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ExitButton.ForeColor = Color.DimGray;
            ExitButton.Location = new Point(208, 262);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(115, 52);
            ExitButton.TabIndex = 4;
            ExitButton.Text = "Exit";
            ExitButton.UseVisualStyleBackColor = false;
            // 
            // ClearedLinesLabel
            // 
            ClearedLinesLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ClearedLinesLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ClearedLinesLabel.Location = new Point(42, 172);
            ClearedLinesLabel.Name = "ClearedLinesLabel";
            ClearedLinesLabel.Size = new Size(312, 31);
            ClearedLinesLabel.TabIndex = 5;
            ClearedLinesLabel.Text = "Lines: 0";
            ClearedLinesLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // GameOverForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(402, 326);
            Controls.Add(ClearedLinesLabel);
            Controls.Add(ExitButton);
            Controls.Add(ScoreLabel);
            Controls.Add(RestartButton);
            Controls.Add(GameOverLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "GameOverForm";
            StartPosition = FormStartPosition.CenterParent;
            Load += GameOverForm_Load;
            KeyUp += GameOverForm_KeyUp;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label GameOverLabel;
        private Button RestartButton;
        private Label ScoreLabel;
        private Button ExitButton;
        private Label ClearedLinesLabel;
    }
}