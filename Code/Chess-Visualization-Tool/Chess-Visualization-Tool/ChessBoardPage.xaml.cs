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

namespace Chess_Visualization_Tool
{
    /// <summary>
    /// Interaction logic for ChessBoardPage.xaml
    /// </summary>
    public partial class ChessBoardPage : Page
    {
        private ChessBoard board = new() { AutoEndgameRules = AutoEndgameRules.All };

        private string[,] BoardArray;

        string SelectedPiece = "";

        public ChessBoardPage()
        {
            InitializeComponent();

            Board.Text = board.ToAscii();

            BoardArray = ConvertBoardStateToArray(board);

            BuildBoard();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            board = new() { AutoEndgameRules = AutoEndgameRules.All };
            Board.Text = board.ToAscii();
            BoardArray = ConvertBoardStateToArray(board);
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
                    if (!IsVaildPiece(ch))
                    {
                        continue;
                    }

                    BoardArray[i, j] = ch + "";

                    j++;
                }
            }

            return BoardArray;
        }

        private static bool IsVaildPiece(char ch)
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

        private static string ConvertToChessNotation(string Cord)
        {
            string output = "";

            string[] spiltCord = Cord.Split(',');
            int x = int.Parse(spiltCord[0]);
            int y = int.Parse(spiltCord[1]);

            switch (x)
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

            return y switch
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

        private void BuildBoard()
        {
            BoardGridBoardGrid.Children.Clear();

            bool IsWhite = true;
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    string Piece = BoardArray[i, j];

                    Button BoardCell = new()
                    {
                        Tag = $"{j},{i}",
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
                if (string.IsNullOrEmpty(SelectedPiece))
                {
                    SelectedPiece = ConvertToChessNotation(tag);
                    HighlightCell(tag);
                }
                else
                {
                    try
                    {
                        board.Move(new Move(SelectedPiece, ConvertToChessNotation(tag)));
                    }
                    catch
                    {
                    }

                    SelectedPiece = "";
                    Board.Text = board.ToAscii();
                    BoardArray = ConvertBoardStateToArray(board);
                    BuildBoard();
                }
            }

        }

        private void HighlightCell(string Cord)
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
