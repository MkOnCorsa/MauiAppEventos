using MauiAppEventos.Models;

namespace MauiAppEventos.Views
{
    public partial class ResumoEventoPage : ContentPage
    {
        public ResumoEventoPage(Evento evento)
        {
            InitializeComponent();

            lblResumo.Text =
                $"🗓️ Nome: {evento.Nome}\n" +
                $"📅 Início: {evento.DataInicio:dd/MM/yyyy}\n" +
                $"📅 Término: {evento.DataTermino:dd/MM/yyyy}\n" +
                $"⏱️ Duração: {evento.DuracaoDias} dias\n" +
                $"📍 Local: {evento.Local}\n" +
                $"👥 Participantes: {evento.NumeroParticipantes}\n" +
                $"💰 Custo total: R$ {evento.CustoTotal:F2}";
        }

        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
