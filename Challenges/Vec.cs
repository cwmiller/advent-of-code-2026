namespace Advent2026.Challenges
{
    internal record Vec(int X, int Y)
    {
        public Vec Add(Vec v) => new(X + v.X, Y + v.Y);

        public Vec Sub(Vec v) => new(X - v.X, Y - v.Y);

        public Vec Mul(Vec v) => new(X * v.X, Y * v.Y);

        public Vec Rotate() => new(-Y, X);
    }
}
