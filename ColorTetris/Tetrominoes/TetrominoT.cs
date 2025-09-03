using ColorTetris.Core;

namespace ColorTetris.Tetrominoes
{
    internal class TetrominoT : Tetromino
    {
        protected override int[][,] RotationStates => new int[][,]
        {
            new int[,]
            {
                { 0, 0, 0 },
                { 1, 1, 1 },
                { 0, 1, 0 }
            },
            new int[,]
            {
                { 0, 1, 0 },
                { 0, 1, 1 },
                { 0, 1, 0 }
            },
            new int[,]
            {
                { 0, 1, 0 },
                { 1, 1, 1 },
                { 0, 0, 0 }
            },
            new int[,]
            {
                { 0, 1, 0 },
                { 1, 1, 0 },
                { 0, 1, 0 }
            },
        };
    }
}
