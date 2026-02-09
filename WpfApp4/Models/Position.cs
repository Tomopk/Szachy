
namespace WpfApp4.Models
{
    public readonly struct Position
    {
        public int Row { get; }
        public int Col { get; }
        public Position(int row, int col) { Row = row; Col = col; }

        public override bool Equals(object? obj) => obj is Position p && p.Row == Row && p.Col == Col;
        public override int GetHashCode() => (Row << 3) ^ Col;
    }
}