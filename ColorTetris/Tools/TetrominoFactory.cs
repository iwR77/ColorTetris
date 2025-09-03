using ColorTetris.Core;
using ColorTetris.Tetrominoes;

namespace ColorTetris.Tools
{
    internal static class TetrominoFactory
    {
        public static Tetromino CreateTetromino(TetrominoType type)
        {
            return type switch
            {
                TetrominoType.T => new TetrominoT(),
                TetrominoType.O => new TetrominoO(),
                TetrominoType.L => new TetrominoL(),
                TetrominoType.J => new TetrominoJ(),
                TetrominoType.I => new TetrominoI(),
                TetrominoType.S => new TetrominoS(),
                TetrominoType.Z => new TetrominoZ(),
                _ => throw new ArgumentException("Unknown piece type")
            };
        }
    }
}
