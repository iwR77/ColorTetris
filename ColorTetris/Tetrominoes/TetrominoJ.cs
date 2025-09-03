using ColorTetris.Core;

namespace ColorTetris.Tetrominoes
{
    internal class TetrominoJ : Tetromino
    {
        protected override int[][,] RotationStates => new int[][,]
        {
            new int[,]
            {
                { 0, 4, 0 },
                { 0, 4, 0 },
                { 4, 4, 0 }
            },
            new int[,]
            {
                { 4, 0, 0 },
                { 4, 4, 4 },
                { 0, 0, 0 }
            },
            new int[,]
            {
                { 0, 4, 4 },
                { 0, 4, 0 },
                { 0, 4, 0 }
            },
            new int[,]
            {
                { 0, 0, 0 },
                { 4, 4, 4 },
                { 0, 0, 4 }
            }
        };
    }
}
