using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool.Pieces
{
    internal static class Rook
    {
        public static List<string> GetValidRookMoves(string[,] boardArray, string selectedPieceLocation, string selectedPieceType)
        {
            List<string> validMoves = [];
            for (int boardX = 0; boardX < 8; boardX++)
            {
                for (int boardY = 0; boardY < 8; boardY++)
                {
                    if (boardArray[boardX, boardY] == selectedPieceType && $"{boardX},{boardY}" == selectedPieceLocation)
                    {
                        for (int i = -1; i <= 1; i += 2)
                        {
                            int moveX = boardX + i;
                            int moveY = boardY + i;

                            // Vertical moves
                            while (moveX >= 0 && moveX < 8)
                            {
                                if (boardArray[moveX, boardY] == ".")
                                {
                                    validMoves.Add($"{moveX},{boardY}");
                                }
                                else if (ChessHelper.IsOpponentPiece(boardArray[moveX, boardY], selectedPieceType))
                                {
                                    validMoves.Add($"{moveX},{boardY}");
                                    break;
                                }
                                else
                                {
                                    break;
                                }
                                moveX += i;
                            }

                            // Horizontal moves
                            while (moveY >= 0 && moveY < 8)
                            {
                                if (boardArray[boardX, moveY] == ".")
                                {
                                    validMoves.Add($"{boardX},{moveY}");
                                }
                                else if (ChessHelper.IsOpponentPiece(boardArray[boardX, moveY], selectedPieceType))
                                {
                                    validMoves.Add($"{boardX},{moveY}");
                                    break;
                                }
                                else
                                {
                                    break;
                                }
                                moveY += i;
                            }
                        }
                        return validMoves;
                    }
                }
            }
            return validMoves;
        }
    }
}
