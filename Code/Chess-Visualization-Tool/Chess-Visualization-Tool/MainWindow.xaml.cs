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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ChessBoard board = new ChessBoard() { AutoEndgameRules = AutoEndgameRules.All };


        public MainWindow()
        {
            InitializeComponent();

            Board.Text = board.ToAscii();

        }

        private void NextMoveButton_Click(object sender, RoutedEventArgs e)
        {
            string start = UserMove.Text.ToString().Split(' ')[0];
            string end = UserMove.Text.ToString().Split(' ')[1];
            board.Move(new Move (start,end));
            Board.Text = board.ToAscii();
            
        }
    }
}