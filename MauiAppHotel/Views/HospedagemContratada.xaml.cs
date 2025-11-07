namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
	public HospedagemContratada()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		Navigation.PopAsync();
    }

    private async void TourButton_Clicked(object sender, EventArgs e)
    {
        // Navega para a página de Tour
        await Navigation.PushAsync(new TourHotel());
    }
}