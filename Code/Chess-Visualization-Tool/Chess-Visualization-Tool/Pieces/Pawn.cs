using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool.Pieces
{
    internal static class Pawn
    {
        public static List<string> GetValidPawnMoves(string[,] boardArray, string selectedPieceLocation, string selectedPieceType, string lastMove)
        {
            List<string> validMoves = [];

            for (int i = 0; i < boardArray.GetLength(0); i++)
            {
                for (int j = 0; j < boardArray.GetLength(1); j++)
                {
                    if (boardArray[i, j] == selectedPieceType && selectedPieceLocation == $"{i},{j}")
                    {
                        if (selectedPieceType == "P") // White
                        {
                            if (i > 0 && boardArray[i - 1, j] == ".")
                            {
                                validMoves.Add($"{i - 1},{j}");
                            }
                            if (i == 6 && boardArray[i - 2, j] == ".")
                            {
                                validMoves.Add($"{i - 2},{j}");
                            }
                            if (i > 0 && j > 0 && ChessHelper.IsBlackPiece(boardArray[i - 1, j - 1]))
                            {
                                validMoves.Add($"{i - 1},{j - 1}");
                            }
                            if (i > 0 && j < 7 && ChessHelper.IsBlackPiece(boardArray[i - 1, j + 1]))
                            {
                                validMoves.Add($"{i - 1},{j + 1}");
                            }
                            if (i == 3 && lastMove != "") // En Passant
                            {
                                string[] lastMoveParts = lastMove.Split('-');
                                string lastMoveStart = lastMoveParts[0];
                                string lastMoveEnd = lastMoveParts[1];
                                string[] startParts = lastMoveStart.Split(',');
                                string[] endParts = lastMoveEnd.Split(',');
                                int startRow = int.Parse(startParts[0]);
                                int startCol = int.Parse(startParts[1]);
                                int endRow = int.Parse(endParts[0]);
                                int endCol = int.Parse(endParts[1]);
                                if (boardArray[endRow, endCol] == "p" && Math.Abs(startRow - endRow) == 2 && Math.Abs(startCol - endCol) == 0)
                                {
                                    if (endRow == i && Math.Abs(endCol - j) == 1)
                                    {
                                        validMoves.Add($"{i - 1},{endCol}");
                                    }
                                }
                            }
                        }
                        else if (selectedPieceType == "p") // Black
                        {
                            if (i < 7 && boardArray[i + 1, j] == ".")
                            {
                                validMoves.Add($"{i + 1},{j}");
                            }
                            if (i == 1 && boardArray[i + 2, j] == ".")
                            {
                                validMoves.Add($"{i + 2},{j}");
                            }
                            if (i < 7 && j > 0 && ChessHelper.IsWhitePiece(boardArray[i + 1, j - 1]))
                            {
                                validMoves.Add($"{i + 1},{j - 1}");
                            }
                            if (i < 7 && j < 7 && ChessHelper.IsWhitePiece(boardArray[i + 1, j + 1]))
                            {
                                validMoves.Add($"{i + 1},{j + 1}");
                            }
                            if (i == 4 && lastMove != "") // En Passant
                            {
                                string[] lastMoveParts = lastMove.Split('-');
                                string lastMoveStart = lastMoveParts[0];
                                string lastMoveEnd = lastMoveParts[1];
                                string[] startParts = lastMoveStart.Split(',');
                                string[] endParts = lastMoveEnd.Split(',');
                                int startRow = int.Parse(startParts[0]);
                                int startCol = int.Parse(startParts[1]);
                                int endRow = int.Parse(endParts[0]);
                                int endCol = int.Parse(endParts[1]);
                                if (boardArray[endRow, endCol] == "P" && Math.Abs(startRow - endRow) == 2 && Math.Abs(startCol - endCol) == 0)
                                {
                                    if (endRow == i && Math.Abs(endCol - j) == 1)
                                    {
                                        validMoves.Add($"{i + 1},{endCol}");
                                    }
                                }
                            }
                        }
                    }
                }
            }


            return validMoves;
        }
    }
}
