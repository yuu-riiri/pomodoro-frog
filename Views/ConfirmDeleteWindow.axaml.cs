using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AppChistes;

/*
 * Ventana de confirmación para eliminar un elemento.
 * 
 * Confirmed: Indica si el usuario confirmó la eliminación.
 * SkipFromNow: Indica si el usuario desea omitir futuras confirmaciones.
 * ConfirmButton_Click: Maneja el evento de clic en el botón de confirmación.
 * CancelButton_Click: Maneja el evento de clic en el botón de cancelación.
 * ToggleSkip_Click: Maneja el evento de clic en el botón para alternar la opción de omitir futuras confirmaciones.
 */
 
public partial class ConfirmDeleteWindow : Window
{
    public bool Confirmed { get; private set; } = false;
    public bool SkipFromNow { get; private set; } = false;

    public ConfirmDeleteWindow()
    {
        InitializeComponent();
    }

    private void ConfirmButton_Click(object? sender, RoutedEventArgs e)
    {
        Confirmed = true;
        SoundHelper.Play("click.wav"); 
        Close();
    }

    private void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        Confirmed = false;
        SoundHelper.Play("click.wav"); 
        Close();
    }

    private void ToggleSkip_Click(object? sender, RoutedEventArgs e)
    {
        SkipFromNow = !SkipFromNow;
        EmptyCheck.IsVisible = !SkipFromNow;
        DoneCheck.IsVisible = SkipFromNow;
        SoundHelper.Play("trash.wav");
    }
}