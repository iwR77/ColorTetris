namespace ColorTetris.Forms
{
    public partial class GameSettingsForm : Form
    {
        public GameSettingsForm()
        {
            InitializeComponent();
        }

        private void GameSettingsForm_Load(object sender, EventArgs e)
        {
            LoadSettings();
            UpdateAllValueLabels();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            SaveSettings();
        }

        private void ResetSettingsButton_Click(object sender, EventArgs e)
        {
            ResetToDefaults();
            UpdateAllValueLabels();
        }

        private void ColumnsCountTrackBar_Scroll(object sender, EventArgs e) =>
            UpdateLabel(ColumnsCountValueLabel, ColumnsCountTrackBar);

        private void RowsCountTrackBar_Scroll(object sender, EventArgs e) =>
            UpdateLabel(RowsCountValueLabel, RowsCountTrackBar);

        private void FallSpeedInMsTrackBar_Scroll(object sender, EventArgs e)
        {
            RoundTrackBarValue(FallSpeedInMsTrackBar, 100);
            UpdateLabel(FallSpeedInMsValueLabel, FallSpeedInMsTrackBar);
        }

        private void UpdateLabel(Label label, TrackBar trackBar)
        {
            label.Text = trackBar.Value.ToString();
        }

        private void RoundTrackBarValue(TrackBar trackBar, int step)
        {
            trackBar.Value = (trackBar.Value / step) * step;
        }

        private void UpdateAllValueLabels()
        {
            UpdateLabel(ColumnsCountValueLabel, ColumnsCountTrackBar);
            UpdateLabel(RowsCountValueLabel, RowsCountTrackBar);
            UpdateLabel(FallSpeedInMsValueLabel, FallSpeedInMsTrackBar);
        }

        private void LoadSettings()
        {
            ColumnsCountTrackBar.Value = Properties.Settings.Default.GridColumns;
            RowsCountTrackBar.Value = Properties.Settings.Default.GridRows;
            FallSpeedInMsTrackBar.Value = Properties.Settings.Default.TetrominoFallSpeedInMs;
        }

        private void SaveSettings()
        {
            Properties.Settings.Default.GridColumns = ColumnsCountTrackBar.Value;
            Properties.Settings.Default.GridRows = RowsCountTrackBar.Value;
            Properties.Settings.Default.TetrominoFallSpeedInMs = FallSpeedInMsTrackBar.Value;
            Properties.Settings.Default.Save();
        }

        private void ResetToDefaults()
        {
            ColumnsCountTrackBar.Value = Properties.Settings.Default.DefaultGridColumns;
            RowsCountTrackBar.Value = Properties.Settings.Default.DefaultGridRows;
            FallSpeedInMsTrackBar.Value = Properties.Settings.Default.DefaultTetrominoFallSpeedInMs;
        }

        private void GameSettingsForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
