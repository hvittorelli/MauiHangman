namespace MauiHangman
{
    public partial class MainPage : ContentPage
    {
        private HangmanGame _game;
        private Random _random = new Random();

        private List<string> _words = new List<string>
        {
            "pineapple", "mountain", "puzzle", "book", "horse",
            "monkey", "forest", "jungle", "whirlpool", "fish"
        };
        public MainPage()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            string randomWord = _words[_random.Next(_words.Count)];
            _game = new HangmanGame(randomWord);
            PlayAgainButton.IsVisible = false;
            GameOverMessage.IsVisible = false;
            EnableLetterButtons();
            UpdateUI();
        }

        private void UpdateUI()
        {
            WordDisplay.Text = string.Join("", _game.CurrentGuess.ToUpper().ToCharArray());
            AttemptsLabel.Text = $"Attempts left: {_game.AttemptsLeft}";
            GuessedLetterLabel.Text = $"{_game.GuessedLetters.ToUpper()}";
            UpdateHangmanImage(_game.IncorrectGuesses);

            if (_game.GameOver)
            {
                GameOverMessage.Text = _game.WordToGuess == _game.CurrentGuess ? "You won!" : $"Game Over! The word was {_game.WordToGuess.ToUpper()}";
                GameOverMessage.IsVisible = true ;
                DisableLetterButtons();
                PlayAgainButton.IsVisible = true ;
            }
        }

        private void UpdateHangmanImage(int incorrectGuesses)
        {
            string imageName = $"hangman{incorrectGuesses}.gif";
            HangmanImage.Source = ImageSource.FromFile(imageName);
        }

        private void DisableLetterButtons()
        {
            foreach (var view in LetterGrid.Children)
            {
                if (view is Button button)
                    button.IsEnabled = false ;
            }
        }

        private void EnableLetterButtons()
        {
            foreach (var view in LetterGrid.Children)
            {
                if (view is Button button)
                {
                    button.IsEnabled = true ;
                }    
            }
        }

        private void LetterButton_Clicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                char guessedLetter = button.Text[0];
                bool correct = _game.GuessLetter(guessedLetter);

                if (correct)
                {
                    button.BackgroundColor = Colors.Green;
                }
                else
                {
                     
                    button.BackgroundColor = Colors.Red;
                }

                button.IsEnabled = false;
                UpdateUI();
            }
        }

        private void PlayAgainButton_Clicked(Object sender, EventArgs e)
        {
            StartNewGame();
        }
    }
}
