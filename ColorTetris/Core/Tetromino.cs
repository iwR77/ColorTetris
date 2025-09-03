namespace ColorTetris.Core
{
    internal abstract class Tetromino
    {
        public Tetromino()
        {
            Pos = new();
            currentRotation = 0;
        }

        public Position Pos { get; }
        public int Rows => RotationStates[currentRotation].GetLength(0);
        public int Columns => RotationStates[currentRotation].GetLength(1);
        protected abstract int[][,] RotationStates { get; }

        private int currentRotation;

        public void RotateCW() => currentRotation = (currentRotation + 1) % RotationStates.Length;
        public void RotateCCW() => currentRotation = currentRotation == 0 ? RotationStates.Length - 1 : currentRotation - 1;
        public void Move(int dx, int dy) => Pos.Offset(dx, dy);
        public int this[int row, int col] => RotationStates[currentRotation][row, col];
    }
}
