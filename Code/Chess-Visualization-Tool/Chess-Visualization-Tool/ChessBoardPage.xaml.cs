using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Chess;
using Chess_Visualization_Tool.Pieces;

namespace Chess_Visualization_Tool
{
    /// <summary>
    /// Interaction logic for ChessBoardPage.xaml
    /// </summary>
    public partial class ChessBoardPage : Page
    {
        private ChessBoard board = new() { AutoEndgameRules = AutoEndgameRules.All };

        private string[,] BoardArray;

        string SelectedPieceLocation = "";

        string lastMove = "";

        public ChessBoardPage()
        {
            InitializeComponent();

            Board.Text = board.ToAscii();

            BuildBoard();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            board = new() { AutoEndgameRules = AutoEndgameRules.All };
            Board.Text = board.ToAscii();
            BuildBoard();
        }

        private static string[,] ConvertBoardStateToArray(ChessBoard Board)
        {
            string[,] BoardArray = new string[8, 8];

            string BoardAscii = Board.ToAscii();
            string[] BoardLines = BoardAscii.Split('\n');

            for (int i = 0; i < 8; i++)
            {
                int j = 0;
                foreach (char ch in BoardLines[i+ 1])
                {
                    if (!ChessHelper.IsVaildPiece(ch))
                    {
                        continue;
                    }

                    BoardArray[i, j] = ch + "";

                    j++;
                }
            }

            return BoardArray;
        }

        private void BuildBoard()
        {
            BoardGridBoardGrid.Children.Clear();
            BoardArray = ConvertBoardStateToArray(board);

            bool IsWhite = true;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    string Piece = BoardArray[i, j];

                    Button BoardCell = new()
                    {
                        Tag = $"{i},{j}",
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0,0,0,0),
                    };

                    BoardCell.Click += Cell_Click;

                    if (IsWhite)
                    {
                        BoardCell.Background = Brushes.Green;
                        IsWhite = false;
                    }
                    else if (!IsWhite)
                    {
                        BoardCell.Background = Brushes.DarkGreen;
                        IsWhite = true;
                    }

                    string imagePath = GetImagePathForPiece(Piece);
                    if (!string.IsNullOrEmpty(imagePath))
                    {
                        Image image = new()
                        {
                            Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute)),
                        };

                        RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.NearestNeighbor);

                        BoardCell.Content = image;
                    }


                    BoardGridBoardGrid.Children.Add(BoardCell);
                    Grid.SetRow(BoardCell, i);
                    Grid.SetColumn(BoardCell, j);
                }
                if (IsWhite)
                {
                    IsWhite = false;
                }
                else if (!IsWhite)
                {
                    IsWhite = true;
                }
            }
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button Cell && Cell.Tag is string tag)
            {
                string NewSelectedPieceLocation = ChessHelper.ConvertToChessNotation(tag);
                if (string.IsNullOrEmpty(SelectedPieceLocation))
                {
                    SelectedPieceLocation = NewSelectedPieceLocation;

                    HighlightValidMoves(PieceHelper.GetValidMoves(BoardArray, tag, ChessHelper.GetPieceTypeFromArray(BoardArray, tag), lastMove));

                    HighlightSelectedCell(tag);
                }
                else
                {
                    try
                    {
                        board.Move(new Move(SelectedPieceLocation, NewSelectedPieceLocation));
                        lastMove = $"{ChessHelper.ConvertToArrayNotation(SelectedPieceLocation)}-{ChessHelper.ConvertToArrayNotation(NewSelectedPieceLocation)}";
                        SelectedPieceLocation = "";
                        BuildBoard();
                    }
                    catch
                    {
                        SelectedPieceLocation = NewSelectedPieceLocation;
                        BuildBoard();
                        HighlightSelectedCell(tag);
                    }

                    Board.Text = board.ToAscii();
                }
            }

        }

        private void HighlightSelectedCell(string Cord)
        {
            string[] spiltCord = Cord.Split(',');
            int x = int.Parse(spiltCord[0]);
            int y = int.Parse(spiltCord[1]);
            foreach (Button Cell in BoardGridBoardGrid.Children)
            {
                if (Cell.Tag is string tag && tag == $"{x},{y}")
                {
                    Cell.Background = Brushes.Yellow;
                }
            }
        }

        private void HighlightValidMoves(List<string> ValidMoves)
        {
            if (ValidMoves == null || ValidMoves.Count == 0)
            {
                return;
            }

            foreach (string move in ValidMoves)
            {
                string[] spiltCord = move.Split(',');
                int x = int.Parse(spiltCord[0]);
                int y = int.Parse(spiltCord[1]);
                foreach (Button Cell in BoardGridBoardGrid.Children)
                {
                    if (Cell.Tag is string tag && tag == $"{x},{y}")
                    {
                        Cell.Background = Brushes.Blue;
                    }
                }
            }
        }

        private static string GetImagePathForPiece(string Piece)
        {
            return Piece switch
            {
                "P" => "pack://application:,,,/Images/White Pieces/spr_pawn_white.png",
                "R" => "pack://application:,,,/Images/White Pieces/spr_tower_white.png",
                "N" => "pack://application:,,,/Images/White Pieces/spr_knight_white.png",
                "B" => "pack://application:,,,/Images/White Pieces/spr_bishop_white.png",
                "Q" => "pack://application:,,,/Images/White Pieces/spr_queen_white.png",
                "K" => "pack://application:,,,/Images/White Pieces/spr_king_white.png",
                "p" => "pack://application:,,,/Images/Black Pieces/spr_pawn_black.png",
                "r" => "pack://application:,,,/Images/Black Pieces/spr_tower_black.png",
                "n" => "pack://application:,,,/Images/Black Pieces/spr_knight_black.png",
                "b" => "pack://application:,,,/Images/Black Pieces/spr_bishop_black.png",
                "q" => "pack://application:,,,/Images/Black Pieces/spr_queen_black.png",
                "k" => "pack://application:,,,/Images/Black Pieces/spr_king_black.png",
                _ => ""
            };
        }

    }
}
