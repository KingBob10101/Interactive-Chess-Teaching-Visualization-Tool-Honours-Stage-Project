using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool.Pieces
{
    internal static class PieceHelper
    {
        public static List<string> GetValidMoves(string[,] boardArray, string selectedPieceLocation, string selectedPieceType, string lastMove)
        {
            List<string> validMoves = [];
            switch(selectedPieceType.ToLower())
            {
                case "k":
                    validMoves = King.GetValidKingMoves(boardArray, selectedPieceType);
                    break;
                case "q":
                    validMoves = Queen.GetValidQueenMoves(boardArray, selectedPieceLocation, selectedPieceType);
                    break;
                case "b":
                    validMoves = Bishop.GetValidBishopMoves(boardArray, selectedPieceLocation, selectedPieceType);
                    break;
                case "n":
                    validMoves = Knight.GetValidKnightMoves(boardArray, selectedPieceLocation, selectedPieceType);
                    break;
                case "r":
                    validMoves = Rook.GetValidRookMoves(boardArray, selectedPieceLocation, selectedPieceType);
                    break;
                case "p":
                    validMoves = Pawn.GetValidPawnMoves(boardArray, selectedPieceLocation, selectedPieceType, lastMove);
                    break;
            }
            return validMoves;
        }
    }
}