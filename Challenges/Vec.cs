namespace Advent2026.Challenges
{
    internal record Vec(int X, int Y)
    {
        public Vec Add(Vec v) => new(X + v.X, Y + v.Y);

        public Vec Sub(Vec v) => new(X - v.X, Y - v.Y);

        public Vec Mul(Vec v) => new(X * v.X, Y * v.Y);

        public Vec Div(Vec v) => new(X / v.X, Y / v.Y);

        public Vec Rotate() => new(-Y, X);

        public static Vec operator +(Vec a, Vec b) => a.Add(b);

        public static Vec operator -(Vec a, Vec b) => a.Sub(b);

        public static Vec operator *(Vec a, Vec b) => a.Mul(b);

        public static Vec operator /(Vec a, Vec b) => a.Div(b);

        public static Vec Up = new(0, -1);

        public static Vec Right = new(1, 0);

        public static Vec Down = new(0, 1);
        
        public static Vec Left = new(-1, 0);
    }
}
