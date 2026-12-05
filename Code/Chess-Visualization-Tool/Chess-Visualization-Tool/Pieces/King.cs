using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool.Pieces
{
    internal static class King
    {
        public static List<string> GetValidKingMoves(string[,] boardArray, string selectedPiece)
        {
            List<string> validMoves = [];
            for (int boardX = 0; boardX < 8; boardX++)
            {
                for (int boardY = 0; boardY < 8; boardY++)
                {
                    if (boardArray[boardX, boardY] == selectedPiece)
                    {
                        for (int pieceGridX = -1; pieceGridX <= 1; pieceGridX++)
                        {
                            for (int pieceGridY = -1; pieceGridY <= 1; pieceGridY++)
                            {
                                if (pieceGridX == 0 && pieceGridY == 0)
                                {
                                    continue;
                                }

                                int moveX = boardX + pieceGridX;
                                int moveY = boardY + pieceGridY;
                                if (moveX >= 0 && moveX < 8 && moveY >= 0 && moveY < 8)
                                {
                                    if (boardArray[moveX, moveY] == "." || 
                                        (ChessHelper.IsWhitePiece(selectedPiece) && ChessHelper.IsBlackPiece(boardArray[moveX, moveY])) || 
                                        (ChessHelper.IsBlackPiece(selectedPiece) && ChessHelper.IsWhitePiece(boardArray[moveX, moveY])))
                                    {
                                        validMoves.Add($"{moveX},{moveY}");
                                    }
                                }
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
