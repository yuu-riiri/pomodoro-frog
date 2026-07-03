using System;
using Avalonia.Threading;

namespace AppChistes;

/*
 * Clase que representa un temporizador de estudio.
 * 
 * SetMinutes: Establece los minutos para el temporizador.
 * Start: Inicia el temporizador.
 * Pause: Pausa el temporizador.
 * Reset: Reinicia el temporizador.
 * OnTick: Evento que se dispara cada segundo con el tiempo restante en formato "mm:ss".
 * OnFinished: Evento que se dispara cuando el temporizador llega a cero.
 */
public class StudyTimer
{
    private DispatcherTimer? _timer;
    private int _remainingSeconds;
    private int _initialMinutes;
    public event Action<string>? OnTick; 
    public event Action? OnFinished;

    // Establece los minutos para el temporizador y reinicia el tiempo restante
    public void SetMinutes(int minutes)
    {
        _initialMinutes = minutes;
        _timer?.Stop();
        _timer = null;
        _remainingSeconds = minutes * 60;

        NotifyDisplay();
    }

    // Constructor que recibe los minutos para el temporizador
    public StudyTimer(int minutes)
    {
        _initialMinutes = minutes;
        _remainingSeconds = minutes * 60; 
    }

    // Inicia el temporizador y configura el evento Tick para actualizar el tiempo restante
    public void Start()
    {
        if (_timer == null)
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
        }
        _timer.Start();
    }

    // Evento que se dispara cada segundo para actualizar el tiempo restante y notificar a la interfaz de usuario
    private void Timer_Tick(object? sender, EventArgs e)
    {
        _remainingSeconds--;

        NotifyDisplay();
        
        if (_remainingSeconds <= 0)
        {
            _timer?.Stop();
            _timer = null;
            _remainingSeconds = _initialMinutes * 60; 
            NotifyDisplay();

            OnFinished?.Invoke();
        }
    }

    // Pausa el temporizador
    public void Pause()
    {
        _timer?.Stop();
    }

    // Reinicia el temporizador y establece el tiempo restante a los minutos iniciales
    public void Reset()
    {
        _timer?.Stop();
        _timer = null;
        _remainingSeconds = _initialMinutes * 60;
        NotifyDisplay();
    }

    // Notifica a la interfaz de usuario el tiempo restante en formato "mm:ss"
    private void NotifyDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;
        OnTick?.Invoke($"{minutes:00}:{seconds:00}");
    }
}