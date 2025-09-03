namespace ColorTetris.Core
{
    internal class _7BagRandomizer
    {
        public _7BagRandomizer()
        {

            random = new();

            bag = new[]
            {
                TetrominoType.T,
                TetrominoType.O,
                TetrominoType.L,
                TetrominoType.J,
                TetrominoType.I,
                TetrominoType.S,
                TetrominoType.Z
            };

            index = 0;

            Snuffle();
        }

        private readonly Random random;
        private readonly TetrominoType[] bag;
        private int index;

        private void Snuffle()
        {
            for (int i = bag.Length - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);

                TetrominoType temp = bag[i];
                bag[i] = bag[j];
                bag[j] = temp;
            }

            index = 0;
        }

        public TetrominoType GetTetrominoType()
        {
            if (index == bag.Length)
            {
                Snuffle();
            }

            return bag[index++];
        }
    }
}
