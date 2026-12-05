using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool.Pieces
{
    internal static class Knight
    {
        public static List<string> GetValidKnightMoves(string[,] boardArray, string selectedPieceLocation, string selectedPieceType)
        {
            List<string> validMoves = [];
            
            for (int i = -2; i <= 2; i++)
            {
                for (int j = -2; j <= 2; j++)
                {
                    if (Math.Abs(i) + Math.Abs(j) == 3) // Maths.Abs = distance from 0.
                    {
                        int newRow = int.Parse(selectedPieceLocation.Split(',')[0]) + i;
                        int newCol = int.Parse(selectedPieceLocation.Split(',')[1]) + j;
                        if (newRow >= 0 && newRow < 8 && newCol >= 0 && newCol < 8)
                        {
                            string targetSquare = boardArray[newRow, newCol];
                            if (boardArray[newRow, newCol] == "." || ChessHelper.IsOpponentPiece(targetSquare, selectedPieceType))
                            {
                                validMoves.Add($"{newRow},{newCol}");
                            }
                        }
                    }
                }
            }
            return validMoves;
        }
    }
}
