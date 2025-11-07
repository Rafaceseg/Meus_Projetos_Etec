using Microsoft.Maui.Controls;

namespace MauiAppHotel.Views
{
    public partial class TourHotel : ContentPage
    {
        public TourHotel()
        {
            InitializeComponent();
        }

        // Evento para o botão "Voltar"
        private void VoltarButton_Clicked(object sender, EventArgs e)
        {
            // Navegação para a página anterior
            Navigation.PopAsync();
        }
    }
}