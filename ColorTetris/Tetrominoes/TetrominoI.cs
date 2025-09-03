using ColorTetris.Core;

namespace ColorTetris.Tetrominoes
{
    internal class TetrominoI : Tetromino
    {
        protected override int[][,] RotationStates => new int[][,]
        {
            new int[,]
            {
                { 0, 5, 0, 0 },
                { 0, 5, 0, 0 },
                { 0, 5, 0, 0 },
                { 0, 5, 0, 0 }
            },
            new int[,]
            {
                { 0, 0, 0, 0 },
                { 5, 5, 5, 5 },
                { 0, 0, 0, 0 },
                { 0, 0, 0, 0 }
            },
            new int[,]
            {
                { 0, 0, 5, 0 },
                { 0, 0, 5, 0 },
                { 0, 0, 5, 0 },
                { 0, 0, 5, 0 }
            },
            new int[,]
            {
                { 0, 0, 0, 0 },
                { 0, 0, 0, 0 },
                { 5, 5, 5, 5 },
                { 0, 0, 0, 0 }
            }
        };
    }
}
