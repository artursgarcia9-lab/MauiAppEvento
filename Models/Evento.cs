using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppEvento.Models
{
    public class Evento
    {        
        public string Nome { get; set; }// Nome do evento

        // Datas do evento
        public DateTime DataInicio { get; set; } = DateTime.Today;
        public DateTime DataFim { get; set; } = DateTime.Today;

        // Informações gerais
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; }
        public double CustoPorParticipante { get; set; }

        // Calcula a duração em dias usando TimeSpan
        public int DuracaoDias
        {
            get
            {
                TimeSpan diferenca = DataFim - DataInicio;
                return diferenca.Days + 1; // adiciona o dia inicial
            }
        }

        // Calcula o custo total com base nos participantes
        public double CustoTotal => NumeroParticipantes * CustoPorParticipante;
    }
}
