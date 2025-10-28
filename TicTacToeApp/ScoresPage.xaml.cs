using System.Threading.Tasks;

namespace TicTacToeApp;

public partial class ScoresPage : ContentPage
{
	public ScoresPage()
	{
		InitializeComponent();
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();

        PlayerWinsLabel.Text = GameStats.PlayerWins.ToString();
        ComputerWinsLabel.Text = GameStats.ComputerWins.ToString();
        DrawsLabel.Text = GameStats.Draws.ToString();
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}