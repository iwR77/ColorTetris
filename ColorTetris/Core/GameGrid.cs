namespace ColorTetris.Core
{
    internal class GameGrid
    {
        public GameGrid(int rows, int cols)
        {
            Rows = rows;
            Columns = cols;

            matrix = new int[rows, cols];
        }

        private int[,] matrix;
        public int Rows { get; private set; }
        public int Columns { get; private set; }

        public void Resize(int rows, int cols)
        {
            Rows = rows;
            Columns = cols;
            matrix = new int[Rows, Columns];
        }

        public void Reset()
        {
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Columns; j++)
                {
                    matrix[i, j] = 0;
                }
            }
        }

        private bool IsInside(int y, int x)
        {
            return y >= 0 && y < Rows && x >= 0 && x < Columns;
        }

        private bool IsEmpty(int y, int x)
        {
            return matrix[y, x] == 0;
        }

        private bool IsRowFull(int row)
        {
            for (int i = 0; i < Columns; i++)
            {
                if (matrix[row, i] == 0)
                {
                    return false;
                }
            }

            return true;
        }

        private void ClearRow(int row)
        {
            for (int i = 0; i < Columns; i++)
            {
                matrix[row, i] = 0;
            }
        }

        private void MoveRowDown(int row, int count)
        {
            for (int i = 0; i < Columns; i++)
            {
                matrix[row + count, i] = matrix[row, i];
                matrix[row, i] = 0;
            }
        }

        public int ClearFullRows()
        {
            int cleared = 0;

            for (int i = Rows - 1; i >= 0; i--)
            {
                if (IsRowFull(i))
                {
                    ClearRow(i);
                    cleared++;
                }
                else if (cleared > 0)
                {
                    MoveRowDown(i, cleared);
                }
            }

            return cleared;
        }

        public void PlaceTetromino(Tetromino tetromino)
        {
            int y, x;

            for (int i = 0; i < tetromino.Rows; i++)
            {
                for (int j = 0; j < tetromino.Columns; j++)
                {
                    if (tetromino[i, j] == 0) continue;

                    y = tetromino.Pos.Y + i;
                    x = tetromino.Pos.X + j;

                    if (IsInside(y, x))
                    {
                        matrix[y, x] = tetromino[i, j];
                    }
                }
            }
        }

        public bool IsCollides(Tetromino tetromino)
        {
            int y, x;

            for (int i = 0; i < tetromino.Rows; i++)
            {
                for (int j = 0; j < tetromino.Columns; j++)
                {
                    if (tetromino[i, j] == 0) continue;

                    y = tetromino.Pos.Y + i;
                    x = tetromino.Pos.X + j;

                    if (!IsInside(y, x) || !IsEmpty(y, x))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsCollides(Tetromino tetromino, int offsetY)
        {
            int y, x;

            for (int i = 0; i < tetromino.Rows; i++)
            {
                for (int j = 0; j < tetromino.Columns; j++)
                {
                    if (tetromino[i, j] == 0) continue;

                    y = tetromino.Pos.Y + i + offsetY;
                    x = tetromino.Pos.X + j;

                    if (!IsInside(y, x) || !IsEmpty(y, x))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public int GetDropDistanceY(Tetromino tetromino)
        {
            int y = 0;

            while (!IsCollides(tetromino, y + 1)) y++;

            return y;
        }


        public int this[int row, int col]
        {
            get => matrix[row, col];
        }
    }
}
