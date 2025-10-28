using System.Threading.Tasks;

namespace TicTacToeApp;

public partial class GamePage : ContentPage
{
	private bool isPlayerTurn = true;
	private Button[,] gameButtons = new Button[3, 3];
	private string difficultyLevel;

	public GamePage(string difficulty)
	{
		InitializeComponent();
		InitializeBoard();
		difficultyLevel = difficulty;

	}

	private void InitializeBoard()
	{
		foreach (var view in GameBoard.Children)
		{
			if (view is Button button)
			{
				int row = Grid.GetRow(button);
				int col = Grid.GetColumn(button);

				gameButtons[row, col] = button;
			}
		}
	}

    private async void GameBoardButton_Clicked(object sender, EventArgs e)
    {
		if (!isPlayerTurn)
		{
			return;
		}

		Button clickedButton = sender as Button;

		if (clickedButton == null || !string.IsNullOrEmpty(clickedButton.Text))
		{
			return;
		}

		clickedButton.Text = "X";
		clickedButton.IsEnabled = false;

		isPlayerTurn = false;

		if (CheckForWinner()) return;

		await Task.Delay(500);

		ComputerMove();
    }

    private void ComputerMove()
    {
        Button buttonToPlay = null;

        if (difficultyLevel == "Trudny")
        {
            buttonToPlay = FindWinningMove();

            if (buttonToPlay == null)
            {
                buttonToPlay = FindBlockingMove();
            }

            if (buttonToPlay == null)
            {
                buttonToPlay = FindStrategicMove();
            }
        }

        if (difficultyLevel == "Œredni")
        {
            buttonToPlay = FindBlockingMove();
        }

        if (buttonToPlay == null)
        {
            var availableButtons = gameButtons.Cast<Button>().Where(b => b.IsEnabled).ToList();
            if (availableButtons.Any())
            {
                var random = new Random();
                int randomIndex = random.Next(0, availableButtons.Count);
                buttonToPlay = availableButtons[randomIndex];
            }
        }

        if (buttonToPlay != null)
        {
            buttonToPlay.Text = "O";
            buttonToPlay.IsEnabled = false;
        }

        if (CheckForWinner()) return;

        isPlayerTurn = true;
    }

    private bool CheckForWinner()
	{
		for (int i = 0; i < 3; i++)
		{
			if (!string.IsNullOrEmpty(gameButtons[i,0].Text) && gameButtons[i,0].Text == gameButtons[i,1].Text && gameButtons[i,1].Text == gameButtons[i,2].Text)
			{
                EndGame(gameButtons[i, 0].Text + " wygrywa!");
                return true;
            }
		}

        for (int i = 0; i < 3; i++)
        {
            if (!string.IsNullOrEmpty(gameButtons[0, i].Text) && gameButtons[0, i].Text == gameButtons[1, i].Text && gameButtons[1, i].Text == gameButtons[2, i].Text)
            {
                EndGame(gameButtons[0, i].Text + " wygrywa!");
                return true;
            }
        }

		if (!string.IsNullOrEmpty(gameButtons[0,0].Text) && gameButtons[0,0].Text == gameButtons[1,1].Text && gameButtons[1,1].Text == gameButtons[2,2].Text)
		{
            EndGame(gameButtons[0, 0].Text + " wygrywa!");
            return true;
        }

		if (!string.IsNullOrEmpty(gameButtons[0, 2].Text) && gameButtons[0, 2].Text == gameButtons[1, 1].Text && gameButtons[1, 1].Text == gameButtons[2, 0].Text)
		{
            EndGame(gameButtons[0, 2].Text + " wygrywa!");
            return true;
        }

		if (gameButtons.Cast<Button>().All(b => !b.IsEnabled))
		{
            EndGame("Remis!");
            return true;
        }

		return false;
    }

	private void RestartGame()
	{
		foreach (Button button in gameButtons)
		{
			button.Text = "";
			button.IsEnabled = true;
		}

		isPlayerTurn = true;
	}

	private async void EndGame(string message)
	{
        if (message.Contains("X wygrywa"))
        {
            GameStats.PlayerWins++;
        }
        else if (message.Contains("O wygrywa"))
        {
            GameStats.ComputerWins++;
        }
        else if (message.Contains("remis"))
        {
            GameStats.Draws++;
        }

        bool playAgain = await DisplayAlert("Koniec Gry", message, "Zagraj ponownie", "Zakoñcz grê");

		if(playAgain)
        {
            RestartGame();
        }
        else
        {
            await Navigation.PopAsync();
        }
	}

    //Poziom œredni 

    private Button FindBlockingMove()
    {
        for (int i = 0; i < 3; i++)
        {
            if (gameButtons[i, 0].Text == "X" && gameButtons[i, 1].Text == "X" && string.IsNullOrEmpty(gameButtons[i, 2].Text)) return gameButtons[i, 2];
            if (gameButtons[i, 0].Text == "X" && string.IsNullOrEmpty(gameButtons[i, 1].Text) && gameButtons[i, 2].Text == "X") return gameButtons[i, 1];
            if (string.IsNullOrEmpty(gameButtons[i, 0].Text) && gameButtons[i, 1].Text == "X" && gameButtons[i, 2].Text == "X") return gameButtons[i, 0];
        }

        for (int i = 0; i < 3; i++)
        {
            if (gameButtons[0, i].Text == "X" && gameButtons[1, i].Text == "X" && string.IsNullOrEmpty(gameButtons[2, i].Text)) return gameButtons[2, i];
            if (gameButtons[0, i].Text == "X" && string.IsNullOrEmpty(gameButtons[1, i].Text) && gameButtons[2, i].Text == "X") return gameButtons[1, i];
            if (string.IsNullOrEmpty(gameButtons[0, i].Text) && gameButtons[1, i].Text == "X" && gameButtons[2, i].Text == "X") return gameButtons[0, i];
        }

        if (gameButtons[0, 0].Text == "X" && gameButtons[1, 1].Text == "X" && string.IsNullOrEmpty(gameButtons[2, 2].Text)) return gameButtons[2, 2];
        if (gameButtons[0, 0].Text == "X" && string.IsNullOrEmpty(gameButtons[1, 1].Text) && gameButtons[2, 2].Text == "X") return gameButtons[1, 1];
        if (string.IsNullOrEmpty(gameButtons[0, 0].Text) && gameButtons[1, 1].Text == "X" && gameButtons[2, 2].Text == "X") return gameButtons[0, 0];

        if (gameButtons[0, 2].Text == "X" && gameButtons[1, 1].Text == "X" && string.IsNullOrEmpty(gameButtons[2, 0].Text)) return gameButtons[2, 0];
        if (gameButtons[0, 2].Text == "X" && string.IsNullOrEmpty(gameButtons[1, 1].Text) && gameButtons[2, 0].Text == "X") return gameButtons[1, 1];
        if (string.IsNullOrEmpty(gameButtons[0, 2].Text) && gameButtons[1, 1].Text == "X" && gameButtons[2, 0].Text == "X") return gameButtons[0, 2];

        return null;
    }

    //Poziom trudny 
    private Button FindWinningMove()
    {
        for (int i = 0; i < 3; i++)
        {
            if (gameButtons[i, 0].Text == "O" && gameButtons[i, 1].Text == "O" && string.IsNullOrEmpty(gameButtons[i, 2].Text)) return gameButtons[i, 2];
            if (gameButtons[i, 0].Text == "O" && string.IsNullOrEmpty(gameButtons[i, 1].Text) && gameButtons[i, 2].Text == "O") return gameButtons[i, 1];
            if (string.IsNullOrEmpty(gameButtons[i, 0].Text) && gameButtons[i, 1].Text == "O" && gameButtons[i, 2].Text == "O") return gameButtons[i, 0];
        }

        for (int i = 0; i < 3; i++)
        {
            if (gameButtons[0, i].Text == "O" && gameButtons[1, i].Text == "O" && string.IsNullOrEmpty(gameButtons[2, i].Text)) return gameButtons[2, i];
            if (gameButtons[0, i].Text == "O" && string.IsNullOrEmpty(gameButtons[1, i].Text) && gameButtons[2, i].Text == "O") return gameButtons[1, i];
            if (string.IsNullOrEmpty(gameButtons[0, i].Text) && gameButtons[1, i].Text == "O" && gameButtons[2, i].Text == "O") return gameButtons[0, i];
        }

        if (gameButtons[0, 0].Text == "O" && gameButtons[1, 1].Text == "O" && string.IsNullOrEmpty(gameButtons[2, 2].Text)) return gameButtons[2, 2];
        if (gameButtons[0, 0].Text == "O" && string.IsNullOrEmpty(gameButtons[1, 1].Text) && gameButtons[2, 2].Text == "O") return gameButtons[1, 1];
        if (string.IsNullOrEmpty(gameButtons[0, 0].Text) && gameButtons[1, 1].Text == "O" && gameButtons[2, 2].Text == "O") return gameButtons[0, 0];

        if (gameButtons[0, 2].Text == "O" && gameButtons[1, 1].Text == "O" && string.IsNullOrEmpty(gameButtons[2, 0].Text)) return gameButtons[2, 0];
        if (gameButtons[0, 2].Text == "O" && string.IsNullOrEmpty(gameButtons[1, 1].Text) && gameButtons[2, 0].Text == "O") return gameButtons[1, 1];
        if (string.IsNullOrEmpty(gameButtons[0, 2].Text) && gameButtons[1, 1].Text == "O" && gameButtons[2, 0].Text == "O") return gameButtons[0, 2];

        return null;
    }

    //Poziom trudny 
    private Button FindStrategicMove()
    {
        if (string.IsNullOrEmpty(gameButtons[1,1].Text))
        {
            return gameButtons[1, 1];
        }

        var corners = new List<Button>
        {
            gameButtons[0,0],
            gameButtons[0,2],
            gameButtons[2,0],
            gameButtons[2,2]
        };

        var availableCorners = corners.Where(b => string.IsNullOrEmpty(b.Text)).ToList();
        if(availableCorners.Any())
        {
            return availableCorners.First();
        }

        var sides = new List<Button>
        {
            gameButtons[0,1],
            gameButtons[1,0],
            gameButtons[1,2],
            gameButtons[2,1]
        };

        var availableSides = sides.Where(b => string.IsNullOrEmpty(b.Text)).ToList();
        if(availableSides.Any())
        {
            return availableSides.First();
        }

        return null;
    }

    private async void GoBackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

