using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool.Pieces
{
    internal static class Bishop
    {
        public static List<string> GetValidBishopMoves(string[,] boardArray, string selectedPieceLocation, string selectedPieceType)
        {
            List<string> validMoves = [];
            int row = int.Parse(selectedPieceLocation.Split(',')[0]);
            int col = int.Parse(selectedPieceLocation.Split(',')[1]);

            int[] directions = [-1, 1];
            foreach (int rowDir in directions)
            {
                foreach (int colDir in directions)
                {
                    int newRow = row + rowDir;
                    int newCol = col + colDir;
                    while (newRow >= 0 && newRow < 8 && newCol >= 0 && newCol < 8)
                    {
                        string targetSquare = boardArray[newRow, newCol];
                        if (targetSquare == ".")
                        {
                            validMoves.Add($"{newRow},{newCol}");
                        }
                        else if (ChessHelper.IsOpponentPiece(targetSquare, selectedPieceType))
                        {
                            validMoves.Add($"{newRow},{newCol}");
                            break;
                        }
                        else
                        {
                            break;
                        }
                        newRow += rowDir;
                        newCol += colDir;
                    }
                }
            }
            return validMoves;
        }
    }
}
