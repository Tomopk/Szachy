
using System.Collections.Generic;

namespace WpfApp4.Models
{
    public class Board
    {
        public ChessPiece?[,] Squares { get; } = new ChessPiece?[8, 8];
        public bool IsWhiteTurn { get; private set; } = true;

        public void InitializeStandardSetup()
        {
            // clear
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    Squares[r, c] = null;

            // Black back rank (row 0)
            Squares[0, 0] = new ChessPiece(PieceType.Rook, false);
            Squares[0, 1] = new ChessPiece(PieceType.Knight, false);
            Squares[0, 2] = new ChessPiece(PieceType.Bishop, false);
            Squares[0, 3] = new ChessPiece(PieceType.Queen, false);
            Squares[0, 4] = new ChessPiece(PieceType.King, false);
            Squares[0, 5] = new ChessPiece(PieceType.Bishop, false);
            Squares[0, 6] = new ChessPiece(PieceType.Knight, false);
            Squares[0, 7] = new ChessPiece(PieceType.Rook, false);
            for (int c = 0; c < 8; c++) Squares[1, c] = new ChessPiece(PieceType.Pawn, false);

            // White back rank (row 7)
            Squares[7, 0] = new ChessPiece(PieceType.Rook, true);
            Squares[7, 1] = new ChessPiece(PieceType.Knight, true);
            Squares[7, 2] = new ChessPiece(PieceType.Bishop, true);
            Squares[7, 3] = new ChessPiece(PieceType.Queen, true);
            Squares[7, 4] = new ChessPiece(PieceType.King, true);
            Squares[7, 5] = new ChessPiece(PieceType.Bishop, true);
            Squares[7, 6] = new ChessPiece(PieceType.Knight, true);
            Squares[7, 7] = new ChessPiece(PieceType.Rook, true);
            for (int c = 0; c < 8; c++) Squares[6, c] = new ChessPiece(PieceType.Pawn, true);

            IsWhiteTurn = true;
        }

        public List<Position> GetLegalMoves(Position from)
        {
            var moves = new List<Position>();
            var piece = Squares[from.Row, from.Col];
            if (piece is null) return moves;
            switch (piece.Type)
            {
                case PieceType.Pawn:
                    AddPawnMoves(from, piece, moves);
                    break;
                case PieceType.Rook:
                    AddSlidingMoves(from, piece, moves, new[] { (1, 0), (-1, 0), (0, 1), (0, -1) });
                    break;
                case PieceType.Bishop:
                    AddSlidingMoves(from, piece, moves, new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) });
                    break;
                case PieceType.Queen:
                    AddSlidingMoves(from, piece, moves, new[] { (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1) });
                    break;
                case PieceType.Knight:
                    AddKnightMoves(from, piece, moves);
                    break;
                case PieceType.King:
                    AddKingMoves(from, piece, moves);
                    break;
            }
            return moves;
        }

        public void MakeMove(Position from, Position to)
        {
            var piece = Squares[from.Row, from.Col];
            if (piece is null) return;
            Squares[to.Row, to.Col] = piece;
            Squares[from.Row, from.Col] = null;

            // promotion: pawn reaches last rank -> queen
            if (piece.Type == PieceType.Pawn)
            {
                if ((piece.IsWhite && to.Row == 0) || (!piece.IsWhite && to.Row == 7))
                {
                    Squares[to.Row, to.Col] = new ChessPiece(PieceType.Queen, piece.IsWhite);
                }
            }

            // change turn
            IsWhiteTurn = !IsWhiteTurn;
        }

        #region Move generation helpers
        private void AddPawnMoves(Position from, ChessPiece piece, List<Position> moves)
        {
            int dir = piece.IsWhite ? -1 : 1;
            int startRow = piece.IsWhite ? 6 : 1;
            int r1 = from.Row + dir;
            if (InBounds(r1, from.Col) && Squares[r1, from.Col] is null)
            {
                moves.Add(new Position(r1, from.Col));
                int r2 = from.Row + 2 * dir;
                if (from.Row == startRow && InBounds(r2, from.Col) && Squares[r2, from.Col] is null)
                    moves.Add(new Position(r2, from.Col));
            }
            // captures
            foreach (int dc in new[] { -1, 1 })
            {
                int rc = from.Row + dir;
                int cc = from.Col + dc;
                if (InBounds(rc, cc) && Squares[rc, cc] is ChessPiece target && target.IsWhite != piece.IsWhite)
                    moves.Add(new Position(rc, cc));
            }
        }

        private void AddSlidingMoves(Position from, ChessPiece piece, List<Position> moves, (int dr, int dc)[] dirs)
        {
            foreach (var (dr, dc) in dirs)
            {
                int r = from.Row + dr, c = from.Col + dc;
                while (InBounds(r, c))
                {
                    if (Squares[r, c] is null)
                    {
                        moves.Add(new Position(r, c));
                    }
                    else
                    {
                        if (Squares[r, c]!.IsWhite != piece.IsWhite)
                            moves.Add(new Position(r, c));
                        break;
                    }
                    r += dr; c += dc;
                }
            }
        }

        private void AddKnightMoves(Position from, ChessPiece piece, List<Position> moves)
        {
            int[] drs = { -2, -1, 1, 2 };
            int[] dcs = { -2, -1, 1, 2 };
            foreach (var dr in drs)
                foreach (var dc in dcs)
                {
                    if (System.Math.Abs(dr) == System.Math.Abs(dc)) continue;
                    int r = from.Row + dr, c = from.Col + dc;
                    if (!InBounds(r, c)) continue;
                    if (Squares[r, c] is null || Squares[r, c]!.IsWhite != piece.IsWhite)
                        moves.Add(new Position(r, c));
                }
        }

        private void AddKingMoves(Position from, ChessPiece piece, List<Position> moves)
        {
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int r = from.Row + dr, c = from.Col + dc;
                    if (!InBounds(r, c)) continue;
                    if (Squares[r, c] is null || Squares[r, c]!.IsWhite != piece.IsWhite)
                        moves.Add(new Position(r, c));
                }
        }

        private static bool InBounds(int r, int c) => r >= 0 && r < 8 && c >= 0 && c < 8;
        #endregion
    }
}