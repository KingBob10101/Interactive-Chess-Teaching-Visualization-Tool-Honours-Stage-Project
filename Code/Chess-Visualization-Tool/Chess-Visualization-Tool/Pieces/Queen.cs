using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool.Pieces
{
    internal static class Queen
    {
        public static List<string> GetValidQueenMoves(string[,] boardArray, string selectedPieceLocation, string selectedPieceType)
        {
            List<string> validMoves = [];

            List<string> dieagnalMoves = Bishop.GetValidBishopMoves(boardArray, selectedPieceLocation, selectedPieceType);
            List<string> straightMoves = Rook.GetValidRookMoves(boardArray, selectedPieceLocation, selectedPieceType);

            validMoves.AddRange(dieagnalMoves);
            validMoves.AddRange(straightMoves);

            return validMoves;
        }
    }
}
