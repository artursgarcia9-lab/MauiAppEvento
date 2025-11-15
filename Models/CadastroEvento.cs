using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace MauiAppEvento.Models
{
    public class CadastroEvento
    {
        // Objeto sendo preenchido pelo usuário na tela
        public Evento Evento { get; set; } = new Evento();

        // Comando executado ao clicar em "Confirmar"
        public ICommand ConfirmarCommand { get; }

        public CadastroEvento()
        {
            // Comando que navega para a tela de resumo
            ConfirmarCommand = new Command(async () =>
            {
                // Envia o objeto preenchido para a próxima página
                await Shell.Current.Navigation.PushAsync(
                    new Views.ResumoEvento(Evento)
                );
            });
        }
    }
}
