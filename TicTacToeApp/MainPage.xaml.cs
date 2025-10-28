using System.Threading.Tasks;

namespace TicTacToeApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void StartGameButton_Clicked(object sender, EventArgs e)
        {
            string selectedDifficulty = "Łatwy";

            if (MediumRadioButton.IsChecked)
            {
                selectedDifficulty = "Średni";
            }
            else if (HardRadioButton.IsChecked)
            {
                selectedDifficulty = "Trudny";
            }

            await Navigation.PushAsync(new GamePage(selectedDifficulty));
        }

        private async void ViewScoresButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ScoresPage());
        }
    }

}
