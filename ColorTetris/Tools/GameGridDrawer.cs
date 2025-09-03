using ColorTetris.Core;

namespace ColorTetris.Tools
{
    internal class GameGridDrawer
    {
        public GameGridDrawer(GameGrid grid) 
        {
            Grid = grid;
        }

        private readonly GameGrid Grid;

        private static readonly Color GridBordersColor = Color.FromArgb(230, 231, 230);
        private static readonly Pen GridBordersPen = new(GridBordersColor, Properties.Settings.Default.GridThicknessInPx);

        private void DrawCell(Graphics device, Brush brush, int x, int y)
        {
            device.FillRectangle(
                brush,
                x * Properties.Settings.Default.CellSize,
                y * Properties.Settings.Default.CellSize,
                Properties.Settings.Default.CellSize,
                Properties.Settings.Default.CellSize
            );
        }
        public void DrawGridLattice(Graphics device, Panel canvas)
        {
            //rows
            for (int i = 1; i < Grid.Rows; i++)
            {
                device.DrawLine(
                    GridBordersPen,
                    0,
                    i * Properties.Settings.Default.CellSize,
                    canvas.Width,
                    i * Properties.Settings.Default.CellSize
                );
            }

            //columns
            for (int i = 1; i < Grid.Columns; i++)
            {
                device.DrawLine(
                    GridBordersPen,
                    i * Properties.Settings.Default.CellSize,
                    0,
                    i * Properties.Settings.Default.CellSize,
                    canvas.Height
                );
            }
        }
        public void DrawGridBorders(Graphics device, Panel canvas)
        {
            device.DrawRectangle(
                GridBordersPen,
                GridBordersPen.Width / 2f,
                GridBordersPen.Width / 2f,
                canvas.Width - GridBordersPen.Width,
                canvas.Height - GridBordersPen.Width
            );
        }
        public void DrawTetromino(Tetromino tetromino, Graphics device)
        {
            int y, x;

            for (int i = 0; i < tetromino.Rows; i++)
            {
                for (int j = 0; j < tetromino.Columns; j++)
                {
                    if (tetromino[i, j] == 0) continue;

                    y = tetromino.Pos.Y + i;
                    x = tetromino.Pos.X + j;

                    DrawCell(device, TetrominoBrushes.GetTetrominoBrush(tetromino[i, j]), x, y);
                }
            }
        }
        public void DrawGridMatrix(Graphics device)
        {
            for (int y = 0; y < Grid.Rows; y++)
            {
                for (int x = 0; x < Grid.Columns; x++)
                {
                    if (Grid[y, x] == 0) continue;

                    DrawCell(device, TetrominoBrushes.GetTetrominoBrush(Grid[y, x]), x, y);
                }
            }
        }
        public void DrawShadowTetromino(Tetromino tetromino, Graphics device)
        {
            int y, x;
            int predictedDropY = Grid.GetDropDistanceY(tetromino);

            for (int i = 0; i < tetromino.Rows; i++)
            {
                for (int j = 0; j < tetromino.Columns; j++)
                {
                    if (tetromino[i, j] == 0) continue;

                    x = tetromino.Pos.X + j;
                    y = tetromino.Pos.Y + i + predictedDropY;

                    DrawCell(device, TetrominoBrushes.ShadowTetrominoBrush, x, y);
                }
            }
        }
    }
}
