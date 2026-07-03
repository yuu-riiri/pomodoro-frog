using System; 
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Threading; 

namespace AppChistes;

/*
 * Clase que representa el ViewModel del personaje de la rana en la aplicación.
 * 
 * Message: Mensaje que la rana está diciendo.
 * IsSpeaking: Indica si la rana está hablando.
 * CurrentPhase: Fase actual del temporizador (trabajando, pausado, descanso).
 * Poke: Método que hace que la rana diga una frase dependiendo de la fase actual.
 * Say: Método que selecciona aleatoriamente una frase de una lista y la muestra.
 * SayOne: Método que muestra un mensaje específico.
 * ShowMessage: Método que muestra un mensaje y lo oculta después de un tiempo determinado.
 */
public partial class FrogViewModel : ObservableObject
{
    [ObservableProperty]
    private string _message = "¡Hola!";
    private DispatcherTimer? _hideTimer; 

    [ObservableProperty]
    private bool _isSpeaking; 

    private readonly Random _random = new();
    public Phase CurrentPhase {get; set;} = Phase.Stopped;

    [RelayCommand]
    private void Poke()
    {
        List<string> phrases = CurrentPhase switch
        {
            Phase.Working => FrogPhrases.Working,
            Phase.Paused => FrogPhrases.Paused,
            Phase.Break => FrogPhrases.Break,
            _ => FrogPhrases.Welcome
        };
        Say(phrases); 
    }

    public void Say(List<string> phrases, bool silent = false)
    {
    int index = _random.Next(phrases.Count);
    ShowMessage(phrases[index], silent);
    }

    public void SayOne(string phrase, bool silent = false)
    {
        ShowMessage(phrase, silent);
    }

    private void ShowMessage(string text, bool silent = false)
{
    if (!silent)
        SoundHelper.Play("frog.wav");
    
    Message = text;
    IsSpeaking = true;

    _hideTimer?.Stop();
    _hideTimer = new DispatcherTimer
    {
        Interval = TimeSpan.FromSeconds(4)
    };
    _hideTimer.Tick += (s, e) =>
    {
        IsSpeaking = false;
        _hideTimer?.Stop();
    };
    _hideTimer.Start();
}
}