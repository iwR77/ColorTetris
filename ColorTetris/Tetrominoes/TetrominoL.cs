using ColorTetris.Core;

namespace ColorTetris.Tetrominoes
{
    internal class TetrominoL : Tetromino
    {
        protected override int[][,] RotationStates => new int[][,]
        {
            new int[,]
            {
                { 0, 3, 0 },
                { 0, 3, 0 },
                { 0, 3, 3 }
            },
            new int[,]
            {
                { 0, 0, 0 },
                { 3, 3, 3 },
                { 3, 0, 0 }
            },
            new int[,]
            {
                { 3, 3, 0 },
                { 0, 3, 0 },
                { 0, 3, 0 }
            },
            new int[,]
            {
                { 0, 0, 3 },
                { 3, 3, 3 },
                { 0, 0, 0 }
            }
        };
    }
}
