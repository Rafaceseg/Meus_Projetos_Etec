using AppEventos.Models;

namespace AppEventos.Views;

public partial class CadastroEventoPage : ContentPage
{
    public CadastroEventoPage()
    {
        InitializeComponent();
        // Binding direto da Página para a model Evento (requisito 1)
        BindingContext = new Evento();
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        if (BindingContext is not Evento evento) return;

        lblErro.IsVisible = false;
        lblErro.Text = string.Empty;

        // Validações simples e objetivas
        if (string.IsNullOrWhiteSpace(evento.Nome))
        {
            ShowError("Informe o nome do evento.");
            return;
        }

        if (string.IsNullOrWhiteSpace(evento.Local))
        {
            ShowError("Informe o local do evento.");
            return;
        }

        if (evento.DataTermino.Date < evento.DataInicio.Date)
        {
            ShowError("A data de término não pode ser anterior à data de início.");
            return;
        }

        if (evento.NumeroParticipantes < 0)
        {
            ShowError("O número de participantes não pode ser negativo.");
            return;
        }

        if (evento.CustoPorParticipante < 0)
        {
            ShowError("O custo por participante não pode ser negativo.");
            return;
        }

        // Navega para a página de resumo passando a própria model como BindingContext
        var resumo = new ResumoEventoPage
        {
            BindingContext = evento
        };

        await Navigation.PushAsync(resumo);
    }

    private void ShowError(string message)
    {
        lblErro.Text = message;
        lblErro.IsVisible = true;
    }
}
