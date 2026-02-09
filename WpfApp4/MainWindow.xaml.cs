using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using WpfApp4.Models;

namespace WpfApp4
{
    public partial class MainWindow : Window
    {
        private Board _board = new();
        private Button[,] _buttons = new Button[8, 8];
        private Position? _selected;
        private List<Position> _highlighted = new();

        public MainWindow()
        {
            InitializeComponent();
            BuildBoardUi();
            NewGame();
        }

        private void BuildBoardUi()
        {
            BoardGrid.Children.Clear();
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var btn = new Button
                    {
                        FontSize = 32,
                        Padding = new Thickness(0),
                        Tag = new Position(r, c)
                    };
                    btn.Click += Square_Click;
                    _buttons[r, c] = btn;
                    BoardGrid.Children.Add(btn);
                }
            }
        }

        private void NewGame()
        {
            _board.InitializeStandardSetup();
            _selected = null;
            _highlighted.Clear();
            UpdateTurnText();
            Render();
        }

        private void UpdateTurnText()
        {
            TurnText.Text = _board.IsWhiteTurn ? "Tura: Biały" : "Tura: Czarny";
        }

        private void Render()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var btn = _buttons[r, c];
                    var piece = _board.Squares[r, c];
                    btn.Content = piece?.Symbol ?? "";
                    btn.Foreground = piece is null ? Brushes.Black : (piece.IsWhite ? Brushes.Black : Brushes.Black);
                    // base square color
                    btn.Background = ((r + c) & 1) == 0 ? Brushes.Beige : Brushes.SaddleBrown;
                    btn.BorderBrush = Brushes.Transparent;
                }
            }

            // highlight selected
            if (_selected is not null)
            {
                var selected = _selected.Value;
                var b = _buttons[selected.Row, selected.Col];
                b.BorderBrush = Brushes.Green;
                b.BorderThickness = new Thickness(3);
            }

            // highlight moves
            foreach (var pos in _highlighted)
            {
                var btn = _buttons[pos.Row, pos.Col];
                if (_board.Squares[pos.Row, pos.Col] is not null)
                    btn.Background = Brushes.OrangeRed;
                else
                    btn.Background = Brushes.Yellow;
            }
        }

        private void Square_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            var pos = (Position)btn.Tag;
            var piece = _board.Squares[pos.Row, pos.Col];

            // if nothing selected -> try to select a piece of current player
            if (_selected is null)
            {
                if (piece is null)
                    return;
                if (piece.IsWhite != _board.IsWhiteTurn)
                    return;
                Select(pos);
                return;
            }

            // if clicked same as selected -> deselect
            if (pos.Equals(_selected))
            {
                Deselect();
                return;
            }

            // try move
            var legal = _board.GetLegalMoves(_selected.Value);
            if (legal.Contains(pos))
            {
                _board.MakeMove(_selected.Value, pos);
                _selected = null;
                _highlighted.Clear();
                UpdateTurnText();
                Render();
            }
            else
            {
                // try selecting another own piece
                if (piece is not null && piece.IsWhite == _board.IsWhiteTurn)
                {
                    Select(pos);
                }
            }
        }

        private void Select(Position pos)
        {
            _selected = pos;
            _highlighted = _board.GetLegalMoves(pos);
            Render();
        }

        private void Deselect()
        {
            _selected = null;
            _highlighted.Clear();
            Render();
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e) => NewGame();
    }
}