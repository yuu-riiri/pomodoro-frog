using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input; 

namespace AppChistes;

/*
 * Clase que representa un elemento de tarea en la aplicación.
 * 
 * Text: Texto de la tarea.
 * IsDone: Indica si la tarea está completada.
 * Toggle: Método que alterna el estado de la tarea y reproduce un sonido si se marca como completada.
 */
public partial class TaskItem : ObservableObject
{
    [ObservableProperty]
    private string _text = "";

    [ObservableProperty]
    private bool _isDone;

    [RelayCommand]
    
    // Alterna el estado de ola tarea
    private void Toggle()
    {
        IsDone = !IsDone; 
        if (IsDone)
            SoundHelper.Play("task_done.wav"); 
    }
}