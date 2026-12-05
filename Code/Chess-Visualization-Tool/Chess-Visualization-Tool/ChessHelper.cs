using Chess;
using System;
using System.Collections.Generic;
using System.Text;

namespace Chess_Visualization_Tool
{
    internal static class ChessHelper
    {
        public static bool IsVaildPiece(char ch)
        {
            return char.ToLower(ch) switch
            {
                'p' => true,
                'r' => true,
                'n' => true,
                'b' => true,
                'q' => true,
                'k' => true,
                '.' => true,
                _ => false
            };
        }
        
        public static bool IsOpponentPiece(string targetSquare, string selectedPieceType)
        {
            return (IsWhitePiece(targetSquare) && IsBlackPiece(selectedPieceType)) ||
                   (IsBlackPiece(targetSquare) && IsWhitePiece(selectedPieceType));
        }
        public static bool IsWhitePiece(string piece)
        {
            return piece == piece.ToUpper() && piece != ".";
        }
        public static bool IsBlackPiece(string piece)
        {
            return piece == piece.ToLower() && piece != ".";
        }

        public static string ConvertToChessNotation(string Cord)
        {
            string output = "";

            string[] spiltCord = Cord.Split(',');
            int row = int.Parse(spiltCord[0]);
            int column = int.Parse(spiltCord[1]);

            switch (column)
            {
                case 0:
                    output = "a";
                    break;
                case 1:
                    output = "b";
                    break;
                case 2:
                    output = "c";
                    break;
                case 3:
                    output = "d";
                    break;
                case 4:
                    output = "e";
                    break;
                case 5:
                    output = "f";
                    break;
                case 6:
                    output = "g";
                    break;
                case 7:
                    output = "h";
                    break;
            }

            return row switch
            {
                0 => output + 8,
                1 => output + 7,
                2 => output + 6,
                3 => output + 5,
                4 => output + 4,
                5 => output + 3,
                6 => output + 2,
                7 => output + 1,
                _ => "",
            };
        }

        public static string ConvertToArrayNotation(string chessNotation)
        {
            char file = chessNotation[0];
            char rank = chessNotation[1];
            int column = file switch
            {
                'a' => 0,
                'b' => 1,
                'c' => 2,
                'd' => 3,
                'e' => 4,
                'f' => 5,
                'g' => 6,
                'h' => 7,
                _ => throw new ArgumentException("Invalid file in chess notation.")
            };
            int row = rank switch
            {
                '8' => 0,
                '7' => 1,
                '6' => 2,
                '5' => 3,
                '4' => 4,
                '3' => 5,
                '2' => 6,
                '1' => 7,
                _ => throw new ArgumentException("Invalid rank in chess notation.")
            };
            return $"{row},{column}";
        }

        public static string GetPieceTypeFromArray(string[,] boardArray, string Cord)
        {
            string[] spiltCord = Cord.Split(',');
            int row = int.Parse(spiltCord[0]);
            int column = int.Parse(spiltCord[1]);
            return boardArray[row, column];
        }
    }
}
