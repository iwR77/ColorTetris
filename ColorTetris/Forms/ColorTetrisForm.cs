using ColorTetris.Core;
using ColorTetris.Forms;
using ColorTetris.Tools;

namespace ColorTetris
{
    public partial class ColorTetrisForm : Form
    {
        public ColorTetrisForm()
        {
            InitializeComponent();
            InitializeGame();
            UpdateGridPanelSize();
            EnablePanelDoubleBuffering(GridPanel);
        }

        private GameGrid grid;
        private GameGridDrawer gridDrawer;
        private _7BagRandomizer _7BagRandomizer;

        private Tetromino currTetromino;
        private Tetromino nextTetromino;

        private bool isGameStarted;
        private int score;
        private int clearedLines;

        private int gridPanelWidth;
        private int gridPanelHeight;

        private void InitializeGame()
        {
            grid = new(Properties.Settings.Default.GridRows, Properties.Settings.Default.GridColumns);
            gridDrawer = new(grid);

            this._7BagRandomizer = new();
            currTetromino = GetTetrominoFromBag();
            nextTetromino = GetTetrominoFromBag();
            isGameStarted = false;
            score = 0;
            clearedLines = 0;
            UpdateGameTimerInterval();
        }
        private void KeepFormCentered()
        {
            this.Location = new(
                (Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2,
                (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2
            );
        }
        private void EnablePanelDoubleBuffering(Panel panel)
        {
            panel.GetType()
                .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(panel, true, null);
        }


        private void ColorTetrisForm_Load(object sender, EventArgs e) => UpdateHighScoreValueLabel();
        private void ColorTetrisForm_Resize(object sender, EventArgs e) => KeepFormCentered();
        private void ColorTetrisForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!isGameStarted) return;

            switch (e.KeyCode)
            {
                case Keys.Space: HardDrop(currTetromino); break;
                case Keys.D: MoveTetrominoRight(currTetromino); break;
                case Keys.A: MoveTetrominoLeft(currTetromino); break;
                case Keys.S: MoveTetrominoDown(currTetromino); break;
                case Keys.R: RotateTetromino(currTetromino); break;

                default: return;
            }

            GridPanel.Invalidate();
        }


        private void GameTimer_Tick(object sender, EventArgs e) => GameTick();


        private void GameGridPanel_Paint(object sender, PaintEventArgs e)
        {
            if (!IsGameOver() && isGameStarted)
            {
                gridDrawer.DrawShadowTetromino(currTetromino, e.Graphics);
                gridDrawer.DrawTetromino(currTetromino, e.Graphics);
            }

            gridDrawer.DrawGridMatrix(e.Graphics);
            gridDrawer.DrawGridLattice(e.Graphics, GridPanel);
            gridDrawer.DrawGridBorders(e.Graphics, GridPanel);
        }
        private void PlayerPerfomancePanel_Paint(object sender, PaintEventArgs e)
            => gridDrawer.DrawGridBorders(e.Graphics, PlayerPerfomancePanel);
        private void HighScorePanel_Paint(object sender, PaintEventArgs e)
            => gridDrawer.DrawGridBorders(e.Graphics, HighScorePanel);


        private void ToggleGameButton_Click(object sender, EventArgs e) => ToggleGame();




        private void GameTick()
        {
            if (!IsGameOver())
            {
                currTetromino.Move(0, 1);

                if (grid.IsCollides(currTetromino))
                {
                    currTetromino.Move(0, -1);
                    grid.PlaceTetromino(currTetromino);

                    currTetromino = nextTetromino;
                    CenterTetrominoHorizontally(currTetromino);
                    nextTetromino = GetTetrominoFromBag();

                    UpdateScoreValueLabel(CalculateScore());
                    UpdateClearedLinesValueLabel(grid.ClearFullRows());
                }
            }
            else
            {
                GameOver();
                return;
            }

            GridPanel.Invalidate();
        }
        private void StartGame()
        {
            GameTimer.Start();
            isGameStarted = true;

            ToggleGameButton.Text = "Stop";
            OpenSettingsFormButton.Enabled = false;
            UpdateHighScoreValueLabel();

            CenterTetrominoHorizontally(currTetromino);
            GridPanel.Focus();
            GridPanel.Invalidate();
        }
        private void ResetGame()
        {
            grid.Reset();
            score = 0;
            clearedLines = 0;
            UpdateScoreValueLabel();
            UpdateClearedLinesValueLabel();
            currTetromino = GetTetrominoFromBag();
            nextTetromino = GetTetrominoFromBag();
            GridPanel.Invalidate();
        }
        private void ToggleGame()
        {
            isGameStarted = !isGameStarted;

            if (isGameStarted)
            {
                StartGame();
            }
            else
            {
                GameOver();
            }
        }
        private void GameOver()
        {
            GameTimer.Stop();
            isGameStarted = false;
            ToggleGameButton.Text = "Run";
            OpenSettingsFormButton.Enabled = true;

            GameOverForm gameOverForm = new(score, clearedLines);

            if (gameOverForm.ShowDialog() == DialogResult.Retry)
            {
                ResetGame();
                ToggleGame();
                return;
            }

            UpdateHighScoreValueLabel();
            ResetGame();
        }
        private bool IsGameOver()
        {
            return grid.IsCollides(currTetromino);
        }


        private void UpdateScoreValueLabel(int value = 0)
        {
            score += value;
            ScoreValueLabel.Text = score.ToString();
        }
        private void UpdateHighScoreValueLabel()
        {
            HighScoreValueLabel.Text = Properties.Settings.Default.HighScore.ToString();
        }
        private void UpdateClearedLinesValueLabel(int count = 0)
        {
            clearedLines += count;
            LinesClearedValueLabel.Text = clearedLines.ToString();
        }
        private void UpdateGameTimerInterval()
        {
            GameTimer.Interval = Properties.Settings.Default.TetrominoFallSpeedInMs;
        }
        private void UpdateGridPanelSize()
        {
            gridPanelHeight = Properties.Settings.Default.GridRows * Properties.Settings.Default.CellSize;
            gridPanelWidth = Properties.Settings.Default.GridColumns * Properties.Settings.Default.CellSize;

            GridPanel.Size = new(gridPanelWidth, gridPanelHeight);
        }
        private int CalculateScore()
        {
            //Score(Interval) = ScoreForTetrominoDrop + multiplier * Interval(max)/Interval

            int scoreForDrop = Properties.Settings.Default.ScoreForTetrominoDrop;
            int multiplier = Properties.Settings.Default.ScoreMultiplier;
            int maxInterval = Properties.Settings.Default.MaxTetrominoFallSpeedInMs;
            int interval = GameTimer.Interval;

            return scoreForDrop + multiplier * (maxInterval / interval);
        }


        private void CenterTetrominoHorizontally(Tetromino tetromino)
        {
            tetromino.Move((grid.Columns - tetromino.Columns) / 2, 0);
        }


        private void RotateTetromino(Tetromino tetromino)
        {
            tetromino.RotateCW();

            if (grid.IsCollides(tetromino))
            {
                tetromino.RotateCCW();
            }
        }
        private void MoveTetrominoLeft(Tetromino tetromino)
        {
            tetromino.Move(-1, 0);

            if (grid.IsCollides(tetromino))
            {
                tetromino.Move(1, 0);
            }
        }
        private void MoveTetrominoRight(Tetromino tetromino)
        {
            tetromino.Move(1, 0);

            if (grid.IsCollides(tetromino))
            {
                tetromino.Move(-1, 0);
            }
        }
        private void MoveTetrominoDown(Tetromino tetromino)
        {
            tetromino.Move(0, 1);

            if (grid.IsCollides(tetromino))
            {
                tetromino.Move(0, -1);
            }
        }
        private void HardDrop(Tetromino tetromino)
        {
            tetromino.Move(0, grid.GetDropDistanceY(tetromino));
            GameTick();
        }


        private Tetromino GetTetrominoFromBag() => TetrominoFactory.CreateTetromino(_7BagRandomizer.GetTetrominoType());


        private void OpenSettingsFormButton_Click(object sender, EventArgs e)
        {
            GameSettingsForm settingsForm = new();

            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                grid.Resize(Properties.Settings.Default.GridRows, Properties.Settings.Default.GridColumns);
                UpdateGridPanelSize();
                GridPanel.Invalidate();

                UpdateGameTimerInterval();
            }
        }
        private void OpenHelpFormButton_Click(object sender, EventArgs e)
        {
            HelpForm helpForm = new();
            helpForm.ShowDialog();
        }
    }
}
