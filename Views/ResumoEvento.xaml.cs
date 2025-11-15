using MauiAppEvento.Models;

namespace MauiAppEvento.Views
{

    public partial class ResumoEvento : ContentPage
    {
        // O construtor recebe o evento criado anteriormente.
        // Assim, esta página exibe um resumo das informações preenchidas.
        public ResumoEvento(Evento evento)
        {
            InitializeComponent(); 

            
            lblNome.Text = $"Evento: {evento.Nome}"; // Preenche os labels com os dados do evento usando interpolação de strings

            
            lblDatas.Text = $"De: {evento.DataInicio:dd/MM/yyyy} até {evento.DataFim:dd/MM/yyyy}"; // Exibe as datas formatadas em dd/MM/yyyy

            
            lblDuracao.Text = $"Duração: {evento.DuracaoDias} dias"; // A propriedade DuracaoDias está na classe Evento e calcula automaticamente

            lblLocal.Text = $"Local: {evento.Local}"; // Preenche os labels com os dados do evento usando interpolação de strings

            lblParticipantes.Text = $"Participantes: {evento.NumeroParticipantes}"; // Preenche os labels com os dados do evento usando interpolação de int


            lblCustoTotal.Text = $"Custo total: R$ {evento.CustoTotal:F2}"; // Exibe o custo total com duas casas decimais
        }
    }
}