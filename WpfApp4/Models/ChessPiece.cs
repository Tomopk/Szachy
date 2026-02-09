
namespace WpfApp4.Models
{
    public class ChessPiece
    {
        public PieceType Type { get; set; }
        public bool IsWhite { get; }
        public string Symbol => GetSymbol();

        public ChessPiece(PieceType type, bool isWhite)
        {
            Type = type;
            IsWhite = isWhite;
        }

        private string GetSymbol()
        {
            return (Type, IsWhite) switch
            {
                (PieceType.King, true) => "\u2654",
                (PieceType.Queen, true) => "\u2655",
                (PieceType.Rook, true) => "\u2656",
                (PieceType.Bishop, true) => "\u2657",
                (PieceType.Knight, true) => "\u2658",
                (PieceType.Pawn, true) => "\u2659",

                (PieceType.King, false) => "\u265A",
                (PieceType.Queen, false) => "\u265B",
                (PieceType.Rook, false) => "\u265C",
                (PieceType.Bishop, false) => "\u265D",
                (PieceType.Knight, false) => "\u265E",
                (PieceType.Pawn, false) => "\u265F",

                _ => "?"
            };
        }
    }
}