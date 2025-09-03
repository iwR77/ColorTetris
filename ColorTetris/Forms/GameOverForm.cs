namespace ColorTetris
{
    public partial class GameOverForm : Form
    {
        public GameOverForm(int score, int lines)
        {
            InitializeComponent();

            this.score = score;
            this.lines = lines;
        }

        private readonly int score;
        private readonly int lines;

        private void GameOverForm_Load(object sender, EventArgs e)
        {
            UpdateScoreLabel();
            UpdateClearedLinesLabel();
        }

        private void UpdateScoreLabel()
        {
            if (score > Properties.Settings.Default.HighScore)
            {
                ScoreLabel.Text = $"New high score: {score}!";
                SetScoreLabelStyle(ScoreLabel, true);

                Properties.Settings.Default.HighScore = score;
                Properties.Settings.Default.Save();
            }
            else
            {
                ScoreLabel.Text = $"Score: {score}";
                SetScoreLabelStyle(ScoreLabel, false);
            }
        }

        private void UpdateClearedLinesLabel()
        {
            ClearedLinesLabel.Text = $"Lines: {lines}";
        }

        private void SetScoreLabelStyle(Label scoreLabel, bool bestScoreReached)
        {
            scoreLabel.ForeColor = bestScoreReached ? Color.Red : Color.Black;
        }

        private void GameOverForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
