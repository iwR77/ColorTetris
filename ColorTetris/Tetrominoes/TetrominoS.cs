using ColorTetris.Core;

namespace ColorTetris.Tetrominoes
{
    internal class TetrominoS : Tetromino
    {
        protected override int[][,] RotationStates => new int[][,]
        {
            new int[,]
            {
                { 0, 6, 6 },
                { 6, 6, 0 },
                { 0, 0, 0 }
            },
            new int[,]
            {
                { 6, 0, 0 },
                { 6, 6, 0 },
                { 0, 6, 0 }
            }
        };
    }
}
