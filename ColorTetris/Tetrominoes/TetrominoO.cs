using ColorTetris.Core;

namespace ColorTetris.Tetrominoes
{
    internal class TetrominoO : Tetromino
    {
        protected override int[][,] RotationStates => new int[][,]
        {
            new int[,]
            {
                { 2, 2 },
                { 2, 2 }
            }
        };
    }
}
