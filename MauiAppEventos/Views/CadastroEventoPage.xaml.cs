using MauiAppEventos.Models;

namespace MauiAppEventos.Views
{
    public partial class CadastroEventoPage : ContentPage
    {
        public CadastroEventoPage()
        {
            InitializeComponent();
        }

        private async void OnConfirmarClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nomeEntry.Text) ||
                    string.IsNullOrWhiteSpace(participantesEntry.Text) ||
                    string.IsNullOrWhiteSpace(localEntry.Text) ||
                    string.IsNullOrWhiteSpace(custoEntry.Text))
                {
                    await DisplayAlert("Erro", "Preencha todos os campos!", "OK");
                    return;
                }

                var evento = new Evento
                {
                    Nome = nomeEntry.Text,
                    DataInicio = dataInicioPicker.Date,
                    DataTermino = dataTerminoPicker.Date,
                    NumeroParticipantes = int.Parse(participantesEntry.Text),
                    Local = localEntry.Text,
                    CustoPorParticipante = double.Parse(custoEntry.Text)
                };

                await Navigation.PushAsync(new ResumoEventoPage(evento));
            }
            catch
            {
                await DisplayAlert("Erro", "Verifique os valores digitados.", "OK");
            }
        }
    }
}
