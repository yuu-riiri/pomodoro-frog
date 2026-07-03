using System.Collections.Generic;

namespace AppChistes;

/*
 * Clase que contiene las frases de la rana para cada estado.
 * 
 * Working: Frases que se muestran cuando la rana está trabajando.
 * Paused: Frases que se muestran cuando la rana está en pausa.
 * Break: Frases que se muestran cuando la rana está en descanso.
 * Welcome: Frases que se muestran al iniciar la aplicación.
 * BreakPaused: Frases que se muestran cuando la rana está en descanso y se pausa.
 * BreakReset: Frases que se muestran cuando la rana está en descanso y se reinicia.
 */
public static class FrogPhrases
{
    public static readonly List<string> Working = new ()
    {
      "¡Concentración! Cada segunda cuenta.",
      "Te estoy viendo... vuelve a estudiar.", 
      "No te distraigas.", 
      "No recuerdo haberte dicho que te tomaras un descanso.",
      "¡Vamos, tú puedes!",
      "Como dijo el gran maestro: .... se me olvidó...",
      "Nada de ver reels. Estás estudiando.",
      "Estudia ahora, descansa después."
    };

    public static readonly List<string> Paused = new ()
    {
        "¿Una PAUSA? que inspiradora decisión.",
        "¿Necesitas ir al baño?", 
        "¿Quieres un café?",
        "A continuar...",
        "¿Pausa estratégica?",
        "¿Pausa para estirarte un poco?",
        "¿Te trabaste?"
    };

    public static readonly List<string> Break = new()
    {
        "Descanso merecido, ¡¡Disfruta tu tiempo libre!!",
        "Te recomiendo salir a caminar un poco.",
        "¿Qué hace una abeja en el gimnasio? ¡Zum-ba! ",
        "¿Cómo se despide un químico? Ácido un placer.",
        "¿Cual es el helado más lento? El de mora.", 
        "¿Porque el tomate no toma café? Porque toma té.",
        "¿Cuál es el café más peligroso? El ex-preso.",
        "Tengo un chiste sobre química... pero no reacciona.",
        "Un león se comió un jabón, ahora es puma.", 
        "¿Qué le dijo un techo a otro? Techo de menos.",
        "Tengo un chiste de papel... mejor no, es muy fino."
    };

    public static readonly List<string> Welcome = new()
    {
        "¡Hola! ¿Todo listo para estudiar?",
        "¡Bienvenido!", 
        "¿Qué vamos a estudiar hoy?",
    };

    public static readonly List<string> BreakPaused = new ()
    {
        "¡Oye! el descanso no se pausa.", 
        "¿Porque pausas el descanso?", 
        "...",
    };

    public static readonly List<string> BreakReset = new()
    {
        "¡Eso es trampa!",
        "Eso no se hace...", 
        "No apruebo esto",
    };
}