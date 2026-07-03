using System.Collections.Generic;

namespace AppChistes;

/*
 * Clase que representa un modo de Pomodoro para el timer.
 * 
 * Name: Nombre del modo.
 * WorkMinutes: Minutos de trabajo.
 * BreakMinutes: Minutos de descanso.
 * FrogComment: Comentario de la rana para el modo.
 * ImageFile: Archivo de imagen asociado al modo.
 */
public record PomodoroMode (string Name, int WorkMinutes, int BreakMinutes, string FrogComment, string ImageFile);

public static class PomodoroModes
{
    public static readonly List<PomodoroMode> All = new()
    {
      new PomodoroMode("Clásido", 25, 5, "¡No puedes fallar con el clásico!", "mode_clasico.png"),
      new PomodoroMode("Medio", 45, 10, "Lo intermedio es idea para concentrarse.", "mode_medio.png"),
      new PomodoroMode("Largo", 60, 15, "¡WOW! el modo intenso. Tú puedes", "mode_largo.png"),  
    };
}
