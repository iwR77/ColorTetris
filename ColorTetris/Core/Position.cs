namespace ColorTetris.Core
{
    internal class Position
    {
        public Position()
        {
            X = 0;
            Y = 0;
        }

        public void Offset(int dx, int dy)
        {
            X += dx;
            Y += dy;
        }

        public int X;
        public int Y;
    }
}
