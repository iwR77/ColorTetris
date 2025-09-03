using ColorTetris.Core;

namespace ColorTetris.Tetrominoes
{
    internal class TetrominoZ : Tetromino
    {
        protected override int[][,] RotationStates => new int[][,]
        {
            new int[,]
            {
                { 7, 7, 0 },
                { 0, 7, 7 },
                { 0, 0, 0 }
            },
            new int[,]
            {
                { 0, 7, 0 },
                { 7, 7, 0 },
                { 7, 0, 0 }
            }
        };
    }
}