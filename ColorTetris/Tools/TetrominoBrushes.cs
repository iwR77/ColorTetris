using ColorTetris.Core;

namespace ColorTetris.Tools
{
    internal static class TetrominoBrushes
    {
        private static readonly SolidBrush TetrominoTBrush = new(Color.FromArgb(255, 12, 115));

        private static readonly SolidBrush TetrominoOBrush = new(Color.FromArgb(255, 226, 56));

        private static readonly SolidBrush TetrominoLBrush = new(Color.FromArgb(13, 255, 114));

        private static readonly SolidBrush TetrominoJBrush = new(Color.FromArgb(13, 194, 255));

        private static readonly SolidBrush TetrominoIBrush = new(Color.FromArgb(56, 118, 254));

        private static readonly SolidBrush TetrominoSBrush = new(Color.FromArgb(245, 56, 254));

        private static readonly SolidBrush TetrominoZBrush = new(Color.FromArgb(255, 142, 11));

        private static readonly SolidBrush DefaultTetrominoBrush = new(Color.Black);

        public static readonly SolidBrush ShadowTetrominoBrush = new(Color.FromArgb(50, Color.Black));

        public static SolidBrush GetTetrominoBrush(int value)
        {
            return (TetrominoType)value switch
            {
                TetrominoType.T => TetrominoTBrush,
                TetrominoType.O => TetrominoOBrush,
                TetrominoType.L => TetrominoLBrush,
                TetrominoType.J => TetrominoJBrush,
                TetrominoType.I => TetrominoIBrush,
                TetrominoType.S => TetrominoSBrush,
                TetrominoType.Z => TetrominoZBrush,
                _ => DefaultTetrominoBrush
            };
        }
    }
}
