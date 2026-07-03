using CommunityToolkit.Mvvm.ComponentModel; 
using CommunityToolkit.Mvvm.Input;

namespace AppChistes; 

/*
 * ViewModel que representa el título de la aplicación y su estado de edición.
 * 
 * Title: Propiedad que almacena el título actual.
 * IsEditing: Indica si el título está en modo de edición.
 * StartEditing: Comando que inicia la edición del título.
 * FinishEditing: Comando que finaliza la edición del título.
 */
 
public partial class TitleViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "MI ESTUDIO DE HOY";

    [ObservableProperty]
    private bool _isEditing; 

    [RelayCommand]
    private void StartEditing()
    {
        SoundHelper.Play("click.wav");
        IsEditing = true; 
    }

    [RelayCommand]
    private void FinishEditing()
    {
        SoundHelper.Play("click.wav");
        IsEditing = false;
    }

    
}