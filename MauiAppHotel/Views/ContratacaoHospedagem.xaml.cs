using System;
using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    App PropriedadesApp;

    public ContratacaoHospedagem()
    {
        InitializeComponent();

        PropriedadesApp = (App)Application.Current;

        // Picker com a lista do App (objetos Quarto)
        pck_quarto.ItemsSource = PropriedadesApp.lista_quartos;
      
        // Seleciona a primeira opção se existir
        if (PropriedadesApp.lista_quartos is not null && PropriedadesApp.lista_quartos.Count > 0)
            pck_quarto.SelectedIndex = 0;

        // Datas
        dtpck_checkin.MinimumDate = DateTime.Now.Date;
        dtpck_checkin.MaximumDate = DateTime.Now.Date.AddMonths(1);

        dtpck_checkout.MinimumDate = dtpck_checkin.Date.AddDays(1);
        dtpck_checkout.MaximumDate = dtpck_checkin.Date.AddMonths(6);
    }

    // Adultos
    private void BtnAddAdultos_Clicked(object sender, EventArgs e)
    {
        if (stp_adultos != null && stp_adultos.Value < stp_adultos.Maximum)
            stp_adultos.Value += stp_adultos.Increment;
    }
    private void BtnSubAdultos_Clicked(object sender, EventArgs e)
    {
        if (stp_adultos != null && stp_adultos.Value > stp_adultos.Minimum)
            stp_adultos.Value -= stp_adultos.Increment;
    }

    // Crianças
    private void BtnAddCriancas_Clicked(object sender, EventArgs e)
    {
        if (stp_criancas != null && stp_criancas.Value < stp_criancas.Maximum)
            stp_criancas.Value += stp_criancas.Increment;
    }
    private void BtnSubCriancas_Clicked(object sender, EventArgs e)
    {
        if (stp_criancas != null && stp_criancas.Value > stp_criancas.Minimum)
            stp_criancas.Value -= stp_criancas.Increment;
    }

    // Check-in: ajustar limites do checkout
    private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        var dataSelecionada = e.NewDate.Date;
        dtpck_checkout.MinimumDate = dataSelecionada.AddDays(1);
        dtpck_checkout.MaximumDate = dataSelecionada.AddMonths(6);
        if (dtpck_checkout.Date < dtpck_checkout.MinimumDate)
            dtpck_checkout.Date = dtpck_checkout.MinimumDate;
    }

    // Avançar
    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (pck_quarto.SelectedItem is not Quarto quarto)
            {
                await DisplayAlert("Atenção", "Selecione uma acomodação antes de continuar.", "OK");
                return;
            }

            var h = new Hospedagem
            {
                QuartoSelecionado = quarto,
                QntAdultos = Convert.ToInt32(stp_adultos?.Value ?? 0),
                QntCriancas = Convert.ToInt32(stp_criancas?.Value ?? 0),
                DataCheckIn = dtpck_checkin.Date,
                DataCheckOut = dtpck_checkout.Date,
            };

            await Navigation.PushAsync(new HospedagemContratada
            {
                BindingContext = h
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }
}
