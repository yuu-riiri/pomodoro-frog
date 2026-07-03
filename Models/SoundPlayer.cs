using System; 
using System.IO; 
using NetCoreAudio; 

namespace AppChistes; 

/*
 * Clase que ayuda a reproducir sonidos en la aplicación. Se usa como método auxiliar. 
 * 
 * Play: Método que reproduce un archivo de sonido dado su nombre.
 */
public static class SoundHelper
{
    private static readonly Player _player = new(); 

    public static async void Play(string fileName)
    {
        try
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, 
                "Assets", fileName); 
            await _player.Play(path);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error de sonido: {ex.Message}");
        }
    }
}