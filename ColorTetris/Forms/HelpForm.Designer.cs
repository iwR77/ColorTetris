namespace ColorTetris.Forms
{
    partial class HelpForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HelpForm));
            HelpLabel = new Label();
            HelpInfoTextBox = new TextBox();
            SuspendLayout();
            // 
            // HelpLabel
            // 
            HelpLabel.AutoSize = true;
            HelpLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            HelpLabel.Location = new Point(270, 23);
            HelpLabel.Name = "HelpLabel";
            HelpLabel.Size = new Size(89, 41);
            HelpLabel.TabIndex = 2;
            HelpLabel.Text = "HELP";
            // 
            // HelpInfoTextBox
            // 
            HelpInfoTextBox.Dock = DockStyle.Bottom;
            HelpInfoTextBox.Font = new Font("Segoe UI", 14F);
            HelpInfoTextBox.Location = new Point(0, 83);
            HelpInfoTextBox.Multiline = true;
            HelpInfoTextBox.Name = "HelpInfoTextBox";
            HelpInfoTextBox.ReadOnly = true;
            HelpInfoTextBox.Size = new Size(611, 411);
            HelpInfoTextBox.TabIndex = 3;
            HelpInfoTextBox.TabStop = false;
            HelpInfoTextBox.Text = resources.GetString("HelpInfoTextBox.Text");
            // 
            // HelpForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(611, 494);
            Controls.Add(HelpInfoTextBox);
            Controls.Add(HelpLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "HelpForm";
            StartPosition = FormStartPosition.CenterParent;
            KeyUp += HelpForm_KeyUp;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label HelpLabel;
        private TextBox HelpInfoTextBox;
    }
}